//! Error classes as Race generates them, with the Race of each in a comment: three levels, fields, `virtual` members,
//! conversions, and errors that are lent, moved, kept and failed again. Each test shows one shape.

use race_std::{At, Error, ErrorClass, Failure, IoError};
use std::fmt;

// public class StockError extends Error, with `sku` and no `init`: built from `sku` alone.
pub struct StockError {
    pub base: Error,
    pub sku: String,
    pub tries: i64,
}

impl fmt::Display for StockError {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        f.write_str(&self.stock_error_message())
    }
}

pub trait StockErrorClass: ErrorClass {
    fn stock_error(&self) -> &StockError;
    fn stock_error_mut(&mut self) -> &mut StockError;

    // public virtual fn retry()
    fn retry(&mut self) {
        self.stock_error_mut().tries += 1;
    }

    // public virtual fn code(): int
    fn code(&self) -> i64 {
        self.stock_error_code()
    }

    fn stock_error_code(&self) -> i64 {
        500
    }

    // public override message: text is "problem with {sku} (code {code()})": it uses a `virtual` member
    fn stock_error_message(&self) -> String {
        format!(
            "problem with {} (code {})",
            self.stock_error().sku,
            self.code()
        )
    }

    // Reaches `code`, which is `virtual`.
    fn advice(&self) -> String {
        format!("{self}, see {}", self.code())
    }
}

impl StockErrorClass for StockError {
    fn stock_error(&self) -> &StockError {
        self
    }

    fn stock_error_mut(&mut self) -> &mut StockError {
        self
    }
}

race_std::error_class!(StockError: dyn StockErrorClass);

// public class OutOfStock extends StockError
pub struct OutOfStock {
    pub base: StockError,
    pub left: i64,
}

impl OutOfStock {
    // Reaches nothing `virtual`.
    fn is_empty(&self) -> bool {
        self.left == 0
    }
}

impl fmt::Display for OutOfStock {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        write!(f, "only {} left of {}", self.left, self.base.sku)
    }
}

pub trait OutOfStockClass: StockErrorClass {
    fn out_of_stock_code(&self) -> i64 {
        409
    }
}

impl StockErrorClass for OutOfStock {
    fn stock_error(&self) -> &StockError {
        &self.base
    }

    fn stock_error_mut(&mut self) -> &mut StockError {
        &mut self.base
    }

    fn code(&self) -> i64 {
        self.out_of_stock_code()
    }
}

impl OutOfStockClass for OutOfStock {}

race_std::error_class!(OutOfStock: dyn StockErrorClass, dyn OutOfStockClass);

// private sealed class Reserved extends OutOfStock
struct Reserved {
    base: OutOfStock,
    until: String,
}

impl fmt::Display for Reserved {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        // "{base.message}, reserved until {until}"
        write!(f, "{}, reserved until {}", self.base, self.until)
    }
}

impl StockErrorClass for Reserved {
    fn stock_error(&self) -> &StockError {
        &self.base.base
    }

    fn stock_error_mut(&mut self) -> &mut StockError {
        &mut self.base.base
    }

    fn code(&self) -> i64 {
        // base.code() + 1
        self.out_of_stock_code() + 1
    }
}

impl OutOfStockClass for Reserved {}

race_std::error_class!(Reserved: dyn StockErrorClass, dyn OutOfStockClass);

// private sealed class Expired extends StockError, with an overridden `code` and nothing of its own
struct Expired {
    base: StockError,
}

impl fmt::Display for Expired {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        f.write_str(&self.stock_error_message())
    }
}

impl StockErrorClass for Expired {
    fn stock_error(&self) -> &StockError {
        &self.base
    }

    fn stock_error_mut(&mut self) -> &mut StockError {
        &mut self.base
    }

    fn code(&self) -> i64 {
        410
    }
}

race_std::error_class!(Expired: dyn StockErrorClass);

// private class ConfigError extends Error, `pass`: built like `Error`.
struct ConfigError {
    base: Error,
}

impl ConfigError {
    // public static fn from(error: IoError): ConfigError, and the same for `StockError`
    fn from_io_error(error: &dyn ErrorClass) -> Failure {
        Failure::from(ConfigError {
            base: Error::new(format!("cannot read: {error}"), None),
        })
    }

    fn from_stock_error(error: &dyn ErrorClass) -> Failure {
        let sku = &error.get::<StockError>().sku;
        Failure::from(ConfigError {
            base: Error::new(format!("bad stock: {sku}"), None),
        })
    }
}

impl fmt::Display for ConfigError {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        f.write_str(self.message_or("ConfigError"))
    }
}

race_std::error_class!(ConfigError);

// private sealed class BadNumber extends ConfigError, with members named like those of the support code
struct BadNumber {
    base: ConfigError,
    key: String,
}

impl BadNumber {
    fn error(&self) -> String {
        format!("error in {}", self.key)
    }

    fn at(&self) -> i64 {
        self.key.len() as i64
    }
}

impl fmt::Display for BadNumber {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        write!(f, "{} is not a number", self.key)
    }
}

race_std::error_class!(BadNumber);

// private class NotFound extends Error, `pass`
struct NotFound {
    base: Error,
}

impl fmt::Display for NotFound {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        f.write_str(self.message_or("NotFound"))
    }
}

race_std::error_class!(NotFound: dyn Retry);

// private sealed class Bad<T> extends Error
struct Bad<T> {
    base: Error,
    value: T,
}

impl<T: fmt::Debug + Send + Sync + 'static> fmt::Display for Bad<T> {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        write!(f, "bad value {:?}", self.value)
    }
}

race_std::error_class!(impl [T: fmt::Debug + Send + Sync + 'static] Bad<T>);

// An interface that an error class implements
trait Retry {
    fn delay(&self) -> i64;
}

impl Retry for NotFound {
    fn delay(&self) -> i64 {
        30
    }
}

// An error that holds an object of a class with children: its trait has `Send + Sync`.
trait AnimalClass: fmt::Debug + Send + Sync {}

#[derive(Debug)]
struct Dog {}

impl AnimalClass for Dog {}

struct Bitten {
    base: Error,
    by: Box<dyn AnimalClass>,
}

impl fmt::Display for Bitten {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        write!(f, "bitten by {:?}", self.by)
    }
}

race_std::error_class!(Bitten);

// private class Wrapped extends Error, with an error in a field, and a child
struct Wrapped {
    base: Error,
    inner: Failure,
}

impl fmt::Display for Wrapped {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        f.write_str(self.message_or("Wrapped"))
    }
}

race_std::error_class!(Wrapped);

struct Doubled {
    base: Wrapped,
}

impl fmt::Display for Doubled {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        f.write_str(self.message_or("Doubled"))
    }
}

race_std::error_class!(Doubled);

// private class MissingFile extends ConfigError, and Gone extends MissingFile, both with `pass`
struct MissingFile {
    base: ConfigError,
}

impl fmt::Display for MissingFile {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        f.write_str(self.message_or("MissingFile"))
    }
}

race_std::error_class!(MissingFile);

struct Gone {
    base: MissingFile,
}

impl fmt::Display for Gone {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        f.write_str(self.message_or("Gone"))
    }
}

race_std::error_class!(Gone);

fn bite() -> Result<(), Failure> {
    Err(Failure::from(Bitten {
        base: Error::new(String::new(), None),
        by: Box::new(Dog {}),
    }))
}

fn doubled() -> Result<(), Failure> {
    Err(Failure::from(Doubled {
        base: Wrapped {
            base: Error::new(String::new(), None),
            inner: take(3).unwrap_err(),
        },
    }))
}

fn unwrap_it() -> Result<(), Failure> {
    match doubled() {
        Ok(()) => Ok(()),
        Err(e) if e.is::<Wrapped>() => {
            Err(e.open::<Wrapped>().inner.at("unwrap_it (main.race:70)"))
        }
        Err(e) => Err(e.at("unwrap_it (main.race:71)")),
    }
}

fn size(r: &Result<String, Failure>) -> usize {
    r.as_ref().map_or(0, |text| text.len())
}

// A struct that holds an error: no `Clone`, no `PartialEq`.
#[derive(Debug)]
pub struct Job {
    pub id: i64,
    pub error: Option<Failure>,
}

fn bad_number(key: &str) -> BadNumber {
    BadNumber {
        base: ConfigError {
            base: Error::new(String::new(), None),
        },
        key: key.to_string(),
    }
}

fn stock_error(sku: &str) -> StockError {
    StockError {
        base: Error::new(String::new(), None),
        sku: sku.to_string(),
        tries: 0,
    }
}

fn reserve(count: i64) -> Result<i64, Failure> {
    if count == 4 {
        return Err(Failure::from(Reserved {
            base: OutOfStock {
                base: stock_error("A-42"),
                left: 1,
            },
            until: "Monday".to_string(),
        })
        .at("reserve (shop.race:20)"));
    }
    Ok(count)
}

// `! StockError`, which fails with every class of the hierarchy
pub fn take(count: i64) -> Result<i64, Failure> {
    if count == 2 {
        return Err(Failure::from(stock_error("A-42")).at("take (shop.race:24)"));
    }
    if count == 3 {
        let error = OutOfStock {
            base: stock_error("A-42"),
            left: 0,
        };
        return Err(Failure::from(error).at("take (shop.race:26)"));
    }
    if count == 5 {
        let error = Expired {
            base: stock_error("A-42"),
        };
        return Err(Failure::from(error).at("take (shop.race:28)"));
    }
    reserve(count).at("take (shop.race:29)")
}

fn run(count: i64) -> Result<i64, Failure> {
    take(count).at("run (main.race:5)")
}

// `log(error: ConfigError)`, lent
fn log(error: &dyn ErrorClass) -> String {
    format!("log: {error}")
}

// `kind(error: Error): text`, `if error is c: ConfigError`
fn kind(error: &dyn ErrorClass) -> String {
    if error.is::<ConfigError>() {
        let c = error;
        return format!("a ConfigError: {c}");
    }
    "another error".to_string()
}

fn int_setting(value: &str) -> Result<i64, Failure> {
    value
        .parse::<i64>()
        .map_err(|_| Failure::from(bad_number(value)).at("int_setting (main.race:30)"))
}

// match int_setting(value)
//     ok n => ...
//     err e: BadNumber => print(log(e))
fn logged(value: &str) -> String {
    match int_setting(value) {
        Ok(n) => format!("{n}"),
        Err(e) if e.is::<BadNumber>() => log(&*e),
        Err(e) => format!("other {e}"),
    }
}

//     err e: BadNumber => fail e
fn failed_again(value: &str) -> Result<i64, Failure> {
    match int_setting(value) {
        Ok(n) => Ok(n),
        Err(e) if e.is::<BadNumber>() => Err(e.at("failed_again (main.race:41)")),
        Err(e) => Err(e.at("failed_again (main.race:42)")),
    }
}

fn load(path: &str) -> Result<String, Failure> {
    std::fs::read_to_string(path)
        .convert(ConfigError::from_io_error)
        .at("load (main.race:50)")
}

fn read(path: &str) -> Result<String, Failure> {
    std::fs::read_to_string(path).at("read (main.race:53)")
}

#[test]
fn three_levels() {
    let error = run(4).unwrap_err();
    assert_eq!(
        error.to_string(),
        "only 1 left of A-42, reserved until Monday"
    );
    assert_eq!(
        error.trace(),
        [
            "reserve (shop.race:20)",
            "take (shop.race:29)",
            "run (main.race:5)"
        ]
    );
    assert!(error.is::<Reserved>() && error.is::<OutOfStock>());
    assert!(error.is::<StockError>() && error.is::<Error>());
    assert!(!error.is::<Expired>() && !error.is::<ConfigError>());
    assert_eq!(error.get::<Reserved>().until, "Monday");
    assert_eq!(error.get::<OutOfStock>().left, 1);
    assert!(!error.get::<OutOfStock>().is_empty());
    assert_eq!(error.get::<StockError>().sku, "A-42");
}

#[test]
fn virtual_members() {
    let codes: Vec<i64> = [2, 3, 4, 5]
        .iter()
        .map(|n| take(*n).unwrap_err().view::<dyn StockErrorClass>().code())
        .collect();
    assert_eq!(codes, [500, 409, 410, 410]);
    let expired = take(5).unwrap_err();
    assert_eq!(expired.to_string(), "problem with A-42 (code 410)");
    assert_eq!(
        expired.view::<dyn StockErrorClass>().advice(),
        "problem with A-42 (code 410), see 410"
    );
}

#[test]
fn matched_by_class() {
    let lines: Vec<String> = [1, 2, 3, 4, 5]
        .iter()
        .map(|n| match run(*n) {
            Ok(n) => format!("taken {n}"),
            Err(e) if e.is::<Reserved>() => format!("until {}", e.get::<Reserved>().until),
            Err(e) if e.is::<OutOfStock>() => format!("{} left", e.get::<OutOfStock>().left),
            Err(e) if e.is::<StockError>() => format!("stock {}", e.get::<StockError>().sku),
            Err(e) => format!("other {e}"),
        })
        .collect();
    assert_eq!(
        lines,
        [
            "taken 1",
            "stock A-42",
            "0 left",
            "until Monday",
            "stock A-42"
        ]
    );
}

#[test]
fn lent_as_its_parent() {
    assert_eq!(logged("x"), "log: x is not a number");
    let bad = bad_number("k");
    assert_eq!(log(&bad), "log: k is not a number");
    assert_eq!(kind(&bad), "a ConfigError: k is not a number");
    assert_eq!(bad.key, "k");
    let failure = Failure::from(bad);
    assert_eq!(kind(&*failure), "a ConfigError: k is not a number");
    assert_eq!(kind(&Error::new("x".to_string(), None)), "another error");
}

#[test]
fn failed_again_after_a_pattern() {
    let error = failed_again("x").unwrap_err();
    assert_eq!(
        error.trace(),
        ["int_setting (main.race:30)", "failed_again (main.race:41)"]
    );
    assert!(error.is::<BadNumber>());
}

#[test]
fn converted_with_from() {
    let error = load("no-such-file").unwrap_err();
    assert!(error.is::<ConfigError>());
    assert_eq!(error.trace(), ["load (main.race:50)"]);
    let cause = error.caused_by().unwrap();
    assert!(cause.is::<IoError>() && cause.trace().is_empty());
    assert!(
        error
            .to_string()
            .starts_with(&format!("cannot read: {cause}"))
    );
    let error = run(3).convert(ConfigError::from_stock_error).unwrap_err();
    assert_eq!(error.to_string(), "bad stock: A-42");
    assert!(error.caused_by().unwrap().is::<OutOfStock>());
    assert_eq!(error.caused_by().unwrap().trace().len(), 2);
}

#[test]
fn io_errors_have_a_trace() {
    let error = read("no-such-file").unwrap_err();
    assert!(error.is::<IoError>() && error.is::<Error>());
    assert_eq!(error.trace(), ["read (main.race:53)"]);
    // match fs.read_text("no-such-file"), handled in place
    match std::fs::read_to_string("no-such-file").map_err(Failure::from) {
        Ok(_) => panic!("unexpected success"),
        Err(e) if e.is::<IoError>() => assert_eq!(log(&*e), format!("log: {e}")),
        Err(e) => panic!("{e}"),
    }
}

#[test]
fn names_like_those_of_the_support_code() {
    let bad = bad_number("k");
    assert_eq!((bad.error().as_str(), bad.at()), ("error in k", 1));
    let error = Failure::from(bad).at("f (main.race:1)");
    assert_eq!(error.trace(), ["f (main.race:1)"]);
}

#[test]
fn without_a_message_prints_its_class() {
    let error = Failure::from(NotFound {
        base: Error::new(String::new(), None),
    });
    assert_eq!(error.to_string(), "NotFound");
    assert!(error.is::<dyn Retry>());
    assert_eq!(error.view::<dyn Retry>().delay(), 30);
    assert_eq!(Error::new(String::new(), None).to_string(), "Error");
    let error = ConfigError {
        base: Error::new("bad file".to_string(), None),
    };
    assert_eq!(error.to_string(), "bad file");
}

#[test]
fn opened_to_move_a_field_out() {
    // match bite(): `err e: Bitten => pets.push(e.by)`
    let mut pets: Vec<Box<dyn AnimalClass>> = Vec::new();
    match bite() {
        Ok(()) => panic!("unexpected success"),
        Err(e) if e.is::<Bitten>() => pets.push(e.open::<Bitten>().by),
        Err(e) => panic!("{e}"),
    }
    assert_eq!(format!("{pets:?}"), "[Dog]");
    // `err e: Wrapped => fail e.inner`, where the error is of a child of `Wrapped`
    let error = unwrap_it().unwrap_err();
    assert!(error.is::<OutOfStock>());
    assert_eq!(error.trace().last(), Some(&"unwrap_it (main.race:70)"));
}

#[test]
fn kept_as_an_interface() {
    // retries.push(e), with `retries: Retry[]`
    let error = Failure::from(NotFound {
        base: Error::new(String::new(), None),
    });
    let retries: Vec<Box<dyn Retry>> = vec![error.into_view::<dyn Retry>()];
    assert_eq!(retries[0].delay(), 30);
}

#[test]
fn changed_by_a_virtual_method() {
    // `err e: StockError => e.retry()`
    let mut error = take(3).unwrap_err();
    error.view_mut::<dyn StockErrorClass>().retry();
    error.view_mut::<dyn StockErrorClass>().retry();
    assert_eq!(error.get::<StockError>().tries, 2);
}

#[test]
fn complete_without_a_last_err() {
    // match take(2): `ok`, then `err e: StockError`, the declared error: no guard on the last arm
    let line = match take(2) {
        Ok(_) => "taken".to_string(),
        Err(e) => format!("{} tries", e.get::<StockError>().tries),
    };
    assert_eq!(line, "0 tries");
}

#[test]
fn just_built() {
    let bad = bad_number("k");
    assert!(bad.trace().is_empty() && bad.caused_by().is_none());
    assert!((&bad as &dyn ErrorClass).is::<ConfigError>());
    assert_eq!(format!("{:?}", (1, &bad)), "(1, k is not a number)");
    let gone = Gone {
        base: MissingFile {
            base: ConfigError {
                base: Error::new(String::new(), None),
            },
        },
    };
    assert_eq!(gone.to_string(), "Gone");
}

#[test]
fn system_result_kept() {
    // r: text ! IoError is fs.read_text("no-such-file")
    let r = std::fs::read_to_string("no-such-file").map_err(Failure::from);
    assert_eq!(size(&r), 0);
    assert!(r.is_err_and(|e| e.is::<IoError>()));
}

#[test]
fn generic_and_holding_an_object() {
    let error = Failure::from(Bad {
        base: Error::new(String::new(), None),
        value: 3,
    });
    assert!(error.is::<Bad<i32>>() && !error.is::<Bad<String>>());
    assert_eq!(error.to_string(), "bad value 3");
    let error = Failure::from(Bitten {
        base: Error::new(String::new(), None),
        by: Box::new(Dog {}),
    });
    assert_eq!(error.to_string(), "bitten by Dog");
}

#[test]
fn crosses_a_task_and_is_kept() {
    let result = std::thread::scope(|scope| scope.spawn(|| run(3)).join().unwrap());
    let job = Job {
        id: 1,
        error: result.err(),
    };
    assert_eq!(
        format!("{job:?}"),
        "Job { id: 1, error: Some(only 0 left of A-42) }"
    );
    let error = job.error.unwrap();
    assert!(error.is::<OutOfStock>());
    assert_eq!(size_of::<Result<i64, Failure>>(), 16);
}

#[test]
fn changed_after_it_is_caught() {
    let mut error = take(3).unwrap_err();
    error.get_mut::<OutOfStock>().left = 7;
    assert_eq!(error.to_string(), "only 7 left of A-42");
}

#[test]
fn passes_to_std() {
    fn f() -> Result<i64, Box<dyn std::error::Error + Send + Sync>> {
        Ok(take(3)?)
    }
    assert_eq!(f().unwrap_err().to_string(), "only 0 left of A-42");
}

// match read("no-such-file"): `err e => fail ConfigError("bad file", source: e)`
fn bad_file() -> Result<String, Failure> {
    match read("no-such-file") {
        Ok(text) => Ok(text),
        Err(e) => Err(Failure::from(ConfigError {
            base: Error::new("bad file".to_string(), Some(e)),
        })
        .at("bad_file (main.race:80)")),
    }
}

#[test]
fn the_cause_given_by_hand_keeps_its_trace() {
    let error = bad_file().unwrap_err();
    assert_eq!(error.to_string(), "bad file");
    assert_eq!(error.trace(), ["bad_file (main.race:80)"]);
    assert_eq!(error.caused_by().unwrap().trace(), ["read (main.race:53)"]);
}

// What an error at the end of `main` prints: the test runs itself in a process that only reports the error.
#[test]
fn report_prints_the_trace_then_each_cause() {
    const CHILD: &str = "RACE_STD_REPORT";
    if std::env::var_os(CHILD).is_some() {
        race_std::report(&bad_file().at("main (main.race:90)").unwrap_err());
        return;
    }
    let output = std::process::Command::new(std::env::current_exe().unwrap())
        .args([
            "report_prints_the_trace_then_each_cause",
            "--exact",
            "--nocapture",
        ])
        .env(CHILD, "1")
        .output()
        .unwrap();
    let cause = std::fs::read_to_string("no-such-file").unwrap_err();
    assert_eq!(
        String::from_utf8(output.stderr).unwrap(),
        format!(
            "error: bad file\n  at bad_file (main.race:80)\n  at main (main.race:90)\n\
             caused by: {cause}\n  at read (main.race:53)\n"
        )
    );
}
