// Written by hand: the Rust that the compiler must emit for main.race.

//! Configuration loading: error classes, `fail`, `try`, `else`, struct defaults and multi-line
//! strings.

use race_std::{At, Error, ErrorClass, Failure};
use std::collections::HashMap;
use std::fmt;

struct ConfigError {
    base: Error,
}

impl fmt::Display for ConfigError {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        f.write_str(self.message_or("ConfigError"))
    }
}

race_std::error_class!(ConfigError);

struct MissingKey {
    base: ConfigError,
    key: String,
}

impl fmt::Display for MissingKey {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        write!(f, "missing key: {}", self.key)
    }
}

race_std::error_class!(MissingKey);

struct BadNumber {
    base: ConfigError,
    key: String,
    value: String,
}

impl fmt::Display for BadNumber {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        write!(f, "{} is not a number: {}", self.key, self.value)
    }
}

race_std::error_class!(BadNumber);

struct BadLine {
    base: ConfigError,
    number: i64,
    line: String,
}

impl fmt::Display for BadLine {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        write!(f, "line {} has no value: {}", self.number, self.line)
    }
}

race_std::error_class!(BadLine);

#[derive(Debug, Clone, PartialEq)]
struct ServerConfig {
    host: String,
    port: i64,
    workers: i64,
    debug: bool,
}

const SAMPLE: &str = "# server.conf\nhost = 10.0.0.7\nport = 9000\ndebug = true";

const BROKEN: &str = "host = 10.0.0.7\nworkers = many";

fn parse_pairs(content: &str) -> Result<HashMap<String, String>, Failure> {
    let mut pairs: HashMap<String, String> = HashMap::new();
    for (index, raw) in content.lines().enumerate() {
        let line = raw.trim();
        if line.is_empty() || line.starts_with("#") {
            continue;
        }
        let (key, value) = line.split_once("=").ok_or_else(|| {
            Failure::from(BadLine {
                base: ConfigError {
                    base: Error::new(String::new(), None),
                },
                number: index as i64 + 1,
                line: line.to_string(),
            })
            .at("parse_pairs (main.race:45)")
        })?;
        pairs.insert(key.trim().to_string(), value.trim().to_string());
    }
    Ok(pairs)
}

fn int_setting(pairs: &HashMap<String, String>, key: &str, default: i64) -> Result<i64, Failure> {
    if let Some(value) = pairs.get(key) {
        return value.parse::<i64>().map_err(|_| {
            Failure::from(BadNumber {
                base: ConfigError {
                    base: Error::new(String::new(), None),
                },
                key: key.to_string(),
                value: value.clone(),
            })
            .at("int_setting (main.race:51)")
        });
    }
    Ok(default)
}

fn load(content: &str) -> Result<ServerConfig, Failure> {
    let pairs = parse_pairs(content).at("load (main.race:55)")?;
    let host = pairs.get("host").ok_or_else(|| {
        Failure::from(MissingKey {
            base: ConfigError {
                base: Error::new(String::new(), None),
            },
            key: "host".to_string(),
        })
        .at("load (main.race:56)")
    })?;
    let mut config = ServerConfig {
        host: host.clone(),
        port: 8080,
        workers: 4,
        debug: false,
    };
    config.port = int_setting(&pairs, "port", config.port).at("load (main.race:58)")?;
    config.workers = int_setting(&pairs, "workers", config.workers).at("load (main.race:59)")?;
    config.debug = pairs.get("debug").map_or("false", |s| s.as_str()) == "true";
    Ok(config)
}

fn main() {
    match load(SAMPLE) {
        Ok(config) => println!("Loaded: {config:?}"),
        Err(e) => println!("Unexpected error: {e}"),
    }

    match load(BROKEN) {
        Ok(config) => println!("Unexpected success: {config:?}"),
        Err(e) if e.is::<BadNumber>() => println!(
            "Invalid number for {}: \"{}\"",
            e.get::<BadNumber>().key,
            e.get::<BadNumber>().value
        ),
        Err(e) => println!("Other error: {e}"),
    }
}
