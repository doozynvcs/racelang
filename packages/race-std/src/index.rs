//! The indexes of a list, which never count from the end at run time, and the slices of a text, by the places of its
//! characters (spec of Race, section 17, rules 12 and 47).

use std::ops::{Bound, RangeBounds};

/// `list[index]`. Its one test is the one of Rust, `index as usize` against the length, so it costs what `list[index as
/// usize]` costs; a negative index is out of range on a 64-bit target. Only the message differs from Rust's.
///
/// ```
/// assert_eq!(*race_std::item(&[1, 2, 3], 2), 3);
/// ```
#[inline(always)]
#[track_caller]
pub fn item<T>(list: &[T], index: i64) -> &T {
    match list.get(index as usize) {
        Some(item) => item,
        None => out_of_range(index, list.len()),
    }
}

/// `list[index]`, to change the element.
#[inline(always)]
#[track_caller]
pub fn item_mut<T>(list: &mut [T], index: i64) -> &mut T {
    let length = list.len();
    match list.get_mut(index as usize) {
        Some(item) => item,
        None => out_of_range(index, length),
    }
}

/// The place of `list[-k]`, an index written as a negative literal, for `k` greater than 0.
///
/// ```
/// let list = [1, 2, 3];
/// assert_eq!(list[race_std::from_end(list.len(), 1)], 3);
/// ```
#[inline(always)]
#[track_caller]
pub fn from_end(length: usize, k: usize) -> usize {
    match length.checked_sub(k) {
        Some(place) => place,
        None => out_of_range(-(k as i64), length),
    }
}

/// A bound of a slice of a text, for [`slice_end`]. The compiler knows which one it is, so no sign is tested when the
/// program runs.
#[derive(Clone, Copy, Debug, PartialEq, Eq)]
pub enum Place {
    /// So many characters from the start, as a bound of [`slice`] counts.
    Start(i64),
    /// So many characters back from the end: a bound written as a negative literal, `-k`.
    End(usize),
}

/// `text[start:end]`, by the places of its characters: a part of the text, without a copy. A place counts from the
/// start: a negative one is out of range, as an index of a list is.
///
/// ```
/// assert_eq!(race_std::slice("été", 1..), "té");
/// ```
#[track_caller]
pub fn slice(text: &str, bounds: impl RangeBounds<i64>) -> &str {
    let start = bounds.start_bound().map(|&index| Place::Start(index));
    let end = bounds.end_bound().map(|&index| Place::Start(index));
    part(text, start, end)
}

/// `text[start:end]` where a bound is written as a negative literal: such a bound walks back from the end, only as far
/// as it counts.
///
/// ```
/// use race_std::Place::{End, Start};
/// assert_eq!(race_std::slice_end("été", End(2)..), "té");
/// assert_eq!(race_std::slice_end("été", Start(1)..End(1)), "t");
/// ```
#[track_caller]
pub fn slice_end(text: &str, bounds: impl RangeBounds<Place>) -> &str {
    part(
        text,
        bounds.start_bound().cloned(),
        bounds.end_bound().cloned(),
    )
}

#[track_caller]
fn part(text: &str, start: Bound<Place>, end: Bound<Place>) -> &str {
    let start = match start {
        Bound::Included(place) => offset(text, place),
        _ => 0,
    };
    let end = match end {
        Bound::Excluded(place) => offset(text, place),
        // The end of its last character, read from the text: the place after it may not exist.
        Bound::Included(place) => {
            let last = offset(text, place);
            match text[last..].chars().next() {
                Some(character) => last + character.len_utf8(),
                None => out_of_range(index(place), text.chars().count()),
            }
        }
        Bound::Unbounded => text.len(),
    };
    match text.get(start..end) {
        Some(part) => part,
        None => panic!("the slice ends before it starts"),
    }
}

/// Where a bound is in the UTF-8 of a text, walked from its start or back from its end.
#[track_caller]
fn offset(text: &str, place: Place) -> usize {
    let mut rest = text.chars();
    match place {
        // A negative index becomes a very large place, so it is out of range without a test of its sign.
        Place::Start(index) => {
            if index != 0 && rest.nth(index as usize - 1).is_none() {
                out_of_range(index, text.chars().count());
            }
            text.len() - rest.as_str().len()
        }
        Place::End(k) => {
            if k != 0 && rest.nth_back(k - 1).is_none() {
                out_of_range(index(place), text.chars().count());
            }
            rest.as_str().len()
        }
    }
}

/// The index as the program wrote it, for its message.
fn index(place: Place) -> i64 {
    match place {
        Place::Start(index) => index,
        Place::End(k) => -(k as i64),
    }
}

#[cold]
#[inline(never)]
#[track_caller]
fn out_of_range(index: i64, length: usize) -> ! {
    panic!("index {index} is out of range: the length is {length}")
}
