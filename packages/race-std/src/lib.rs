//! The Rust side of the Race library, for the crates that Race generates: the class `Error`, the trace of an
//! error, the errors of the system and, with the feature `python`, of Python; and the indexes that count from the
//! end, and the characters of a text.
//!
//! A Race function that can fail, whatever its error class, gives a `Result<T, Failure>`. Section 17 of the
//! specification of Race says how errors become Rust (rules 41 to 46), and indexes (rules 12, 17 and 47).
//!
//! The crate has one `unsafe` line, in `index.rs`. It tells the optimizer that an index which has just been tested is
//! in range, so that it is not tested twice. The compiler refuses any other.

#![warn(missing_docs)]
#![deny(unsafe_code)]

use std::any::{Any, TypeId};
use std::error::Error as StdError;
use std::ops::{Deref, DerefMut};
use std::{fmt, io};

mod index;
#[cfg(feature = "python")]
mod python;

pub use index::{bound, char_at, character, item, item_mut, slice};
#[cfg(feature = "python")]
pub use python::PyError;

/// The class `Error`, and the part that every error class embeds.
pub struct Error {
    message: String,
    source: Option<Failure>,
    trace: Vec<&'static str>,
}

impl Error {
    /// An error with its message, which may be empty, and the error that caused it.
    pub fn new(message: String, source: Option<Failure>) -> Error {
        Error {
            message,
            source,
            trace: Vec::new(),
        }
    }
}

impl fmt::Display for Error {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        f.write_str(self.message_or("Error"))
    }
}

/// An object of the class `Error` or of a subclass. It prints as its message.
pub trait ErrorClass: StdError + Any + Send + Sync {
    /// The part that belongs to the class `Error`.
    fn error(&self) -> &Error;

    /// The part that belongs to the class `Error`, to change it.
    fn error_mut(&mut self) -> &mut Error;

    /// The part of the object that belongs to one class: its own, or one of its parents'.
    fn part(&self, class: TypeId) -> Option<&dyn Any>;

    /// The same part, to change it.
    fn part_mut(&mut self, class: TypeId) -> Option<&mut dyn Any>;

    /// The same part, taken out of the object.
    fn into_part(self: Box<Self>, class: TypeId) -> Option<Box<dyn Any>>;

    /// Answers a question "are you a `T`?", an `Option<Casts<T>>`, for each trait `T` of the object.
    fn offer(&self, _question: &mut dyn Any) {}

    /// What `report` prints after the trace.
    fn details(&self) {}

    /// The message of an error whose class does not override it: the class's name without one.
    fn message_or<'a>(&'a self, class: &'a str) -> &'a str {
        let message = &self.error().message;
        if message.is_empty() { class } else { message }
    }

    /// The error that this one was made from.
    fn caused_by(&self) -> Option<&dyn ErrorClass> {
        self.error().source.as_deref()
    }

    /// The places the error left, `take (shop.race:14)`, the first one first.
    fn trace(&self) -> &[&'static str] {
        &self.error().trace
    }
}

/// How to see an error through a trait `T`: an interface, or a class with `virtual` members.
pub struct Casts<T: ?Sized + 'static> {
    /// Lent.
    pub by_ref: fn(&dyn Any) -> Option<&T>,
    /// Lent to be changed.
    pub by_mut: fn(&mut dyn Any) -> Option<&mut T>,
    /// Owned.
    pub by_box: fn(Box<dyn Any>) -> Option<Box<T>>,
}

impl dyn ErrorClass {
    fn casts<T: ?Sized + 'static>(&self) -> Option<Casts<T>> {
        let mut answer: Option<Casts<T>> = None;
        self.offer(&mut answer);
        answer
    }

    /// Whether the error is a `T`: of that class, of a subclass, or with that interface (`dyn T`).
    pub fn is<T: ?Sized + 'static>(&self) -> bool {
        self.part(TypeId::of::<T>()).is_some() || self.casts::<T>().is_some()
    }

    /// The fields that the class `T` declares, `T` being a class the error is known to have.
    pub fn get<T: ErrorClass>(&self) -> &T {
        self.part(TypeId::of::<T>())
            .and_then(|part| part.downcast_ref())
            .expect("the error has this class")
    }

    /// The same fields, to change them.
    pub fn get_mut<T: ErrorClass>(&mut self) -> &mut T {
        self.part_mut(TypeId::of::<T>())
            .and_then(|part| part.downcast_mut())
            .expect("the error has this class")
    }

    /// The error through a trait `T` that it is known to have.
    pub fn view<T: ?Sized + 'static>(&self) -> &T {
        self.casts::<T>()
            .and_then(|casts| (casts.by_ref)(self))
            .expect("the error has this trait")
    }

    /// The same view, to change the error.
    pub fn view_mut<T: ?Sized + 'static>(&mut self) -> &mut T {
        self.casts::<T>()
            .and_then(|casts| (casts.by_mut)(self))
            .expect("the error has this trait")
    }
}

/// An error of any class, as a Race function gives it: `! E`, for every `E`.
///
/// Rust does not know which classes a function fails with: its documentation lists them under "Errors".
/// Test for one, or for a parent, with `is`, and read its fields with `get`:
///
/// ```
/// # use race_std::{Error, Failure};
/// # let failure = Failure::from(Error::new("bad file".to_string(), None));
/// if failure.is::<Error>() {
///     println!("{}", failure.get::<Error>());
/// }
/// ```
///
/// Inside a `Box<dyn std::error::Error>`, the class is found through `Failure`, not directly:
///
/// ```
/// # use race_std::{Error, Failure};
/// # let error: Box<dyn std::error::Error> = Failure::from(Error::new("bad file".to_string(), None)).into();
/// assert!(error.downcast_ref::<Failure>().is_some_and(|failure| failure.is::<Error>()));
/// assert!(error.downcast_ref::<Error>().is_none());
/// ```
pub struct Failure(Box<dyn ErrorClass>);

impl Failure {
    /// The same error, with one more place in its trace.
    #[cold]
    pub fn at(mut self, place: &'static str) -> Failure {
        self.0.error_mut().trace.push(place);
        self
    }

    /// The error that `from` makes of this one, with this one as its cause unless `from` gave another.
    #[cold]
    pub fn convert(self, from: impl FnOnce(&dyn ErrorClass) -> Failure) -> Failure {
        let mut result = from(&*self.0);
        result.0.error_mut().source.get_or_insert(self);
        result
    }

    /// The part that the class `T` declares, taken out of the error: the rest of it is dropped.
    pub fn open<T: ErrorClass>(self) -> T {
        self.0
            .into_part(TypeId::of::<T>())
            .and_then(|part| part.downcast().ok())
            .map(|part| *part)
            .expect("the error has this class")
    }

    /// The whole error through a trait, to keep it as that trait.
    pub fn into_view<T: ?Sized + 'static>(self) -> Box<T> {
        self.casts::<T>()
            .and_then(|casts| (casts.by_box)(self.0))
            .expect("the error has this trait")
    }
}

impl<E: ErrorClass> From<E> for Failure {
    fn from(error: E) -> Self {
        Failure(Box::new(error))
    }
}

impl Deref for Failure {
    type Target = dyn ErrorClass;

    fn deref(&self) -> &Self::Target {
        &*self.0
    }
}

impl DerefMut for Failure {
    fn deref_mut(&mut self) -> &mut Self::Target {
        &mut *self.0
    }
}

impl fmt::Debug for Failure {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        fmt::Display::fmt(&self.0, f)
    }
}

impl fmt::Display for Failure {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        fmt::Display::fmt(&self.0, f)
    }
}

impl StdError for Failure {
    fn source(&self) -> Option<&(dyn StdError + 'static)> {
        StdError::source(&*self.0)
    }
}

/// What `try` adds to a result.
pub trait At<T> {
    /// Adds a place to the trace of the error, and changes nothing else.
    fn at(self, place: &'static str) -> Result<T, Failure>;

    /// Turns the error into the one that `from` makes of it.
    fn convert(self, from: impl FnOnce(&dyn ErrorClass) -> Failure) -> Result<T, Failure>;
}

impl<T, E: Into<Failure>> At<T> for Result<T, E> {
    #[inline]
    fn at(self, place: &'static str) -> Result<T, Failure> {
        self.map_err(|error| error.into().at(place))
    }

    #[inline]
    fn convert(self, from: impl FnOnce(&dyn ErrorClass) -> Failure) -> Result<T, Failure> {
        self.map_err(|error| error.into().convert(from))
    }
}

/// Prints an error that reached the end of `main`.
pub fn report(error: &Failure) {
    eprintln!("error: {error}");
    let mut next: Option<&dyn ErrorClass> = Some(&**error);
    while let Some(error) = next {
        for place in error.trace() {
            eprintln!("  at {place}");
        }
        error.details();
        next = error.caused_by();
        if let Some(cause) = next {
            eprintln!("caused by: {cause}");
        }
    }
}

/// What every error class does in the same way. Its parent is its field `base`, and its message is its `Display`.
///
/// After the class come the traits it can be seen through, then, in braces, the methods of [`ErrorClass`] it writes
/// itself.
#[macro_export]
macro_rules! error_class {
    (impl [$($generics:tt)*] $class:ty $(: $($as:ty),+ $(,)?)? $({ $($method:tt)* })?) => {
        impl<$($generics)*> std::fmt::Debug for $class {
            fn fmt(&self, f: &mut std::fmt::Formatter<'_>) -> std::fmt::Result {
                std::fmt::Display::fmt(self, f)
            }
        }

        impl<$($generics)*> std::error::Error for $class {
            fn source(&self) -> Option<&(dyn std::error::Error + 'static)> {
                std::error::Error::source(&self.base)
            }
        }

        impl<$($generics)*> $crate::ErrorClass for $class {
            fn error(&self) -> &$crate::Error {
                $crate::ErrorClass::error(&self.base)
            }

            fn error_mut(&mut self) -> &mut $crate::Error {
                $crate::ErrorClass::error_mut(&mut self.base)
            }

            fn part(&self, class: std::any::TypeId) -> Option<&dyn std::any::Any> {
                if class == std::any::TypeId::of::<Self>() {
                    Some(self)
                } else {
                    $crate::ErrorClass::part(&self.base, class)
                }
            }

            fn part_mut(&mut self, class: std::any::TypeId) -> Option<&mut dyn std::any::Any> {
                if class == std::any::TypeId::of::<Self>() {
                    Some(self)
                } else {
                    $crate::ErrorClass::part_mut(&mut self.base, class)
                }
            }

            fn into_part(self: Box<Self>, class: std::any::TypeId) -> Option<Box<dyn std::any::Any>> {
                if class == std::any::TypeId::of::<Self>() {
                    Some(self)
                } else {
                    $crate::ErrorClass::into_part(Box::new(self.base), class)
                }
            }

            $(fn offer(&self, question: &mut dyn std::any::Any) {
                $(if let Some(answer) = question.downcast_mut::<Option<$crate::Casts<$as>>>() {
                    *answer = Some($crate::Casts {
                        by_ref: |error| Some(error.downcast_ref::<$class>()?),
                        by_mut: |error| Some(error.downcast_mut::<$class>()?),
                        by_box: |error| Some(error.downcast::<$class>().ok()?),
                    });
                })+
            })?

            $($($method)*)?
        }
    };
    ($class:ty $(: $($as:ty),+ $(,)?)? $({ $($method:tt)* })?) => {
        $crate::error_class!(impl [] $class $(: $($as),+)? $({ $($method)* })?);
    };
}

impl fmt::Debug for Error {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        fmt::Display::fmt(self, f)
    }
}

impl StdError for Error {
    fn source(&self) -> Option<&(dyn StdError + 'static)> {
        self.source.as_ref().map(|source| source as _)
    }
}

impl ErrorClass for Error {
    fn error(&self) -> &Error {
        self
    }

    fn error_mut(&mut self) -> &mut Error {
        self
    }

    fn part(&self, class: TypeId) -> Option<&dyn Any> {
        (class == TypeId::of::<Error>()).then_some(self as _)
    }

    fn part_mut(&mut self, class: TypeId) -> Option<&mut dyn Any> {
        (class == TypeId::of::<Error>()).then_some(self as _)
    }

    fn into_part(self: Box<Self>, class: TypeId) -> Option<Box<dyn Any>> {
        (class == TypeId::of::<Error>()).then_some(self as _)
    }
}

/// The class `IoError`: an error of the system, such as a missing file.
pub struct IoError {
    base: Error,
    /// The error of `std`.
    pub error: io::Error,
}

impl fmt::Display for IoError {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        fmt::Display::fmt(&self.error, f)
    }
}

error_class!(IoError);

impl From<io::Error> for Failure {
    #[cold]
    fn from(error: io::Error) -> Self {
        let base = Error::new(String::new(), None);
        Failure::from(IoError { base, error })
    }
}
