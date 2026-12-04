// Written by hand: the Rust that the compiler must emit for main.race.

//! Sign-up checks: regular expression literals, a flag, captures and replacement.

use regex::Regex;
use std::sync::LazyLock;

static EMAIL: LazyLock<Regex> =
    LazyLock::new(|| Regex::new(r"^[\w.+-]+@[\w-]+(\.[\w-]+)+$").unwrap());
static PHONE: LazyLock<Regex> = LazyLock::new(|| Regex::new(r"^\+?[0-9 ]{7,15}$").unwrap());
static DATE: LazyLock<Regex> = LazyLock::new(|| Regex::new(r"^(\d{4})-(\d{2})-(\d{2})$").unwrap());
static REGEX_1: LazyLock<Regex> = LazyLock::new(|| Regex::new(r"\s+").unwrap());
static REGEX_2: LazyLock<Regex> = LazyLock::new(|| Regex::new(r"(?i)hello").unwrap());

#[derive(Debug, Clone, PartialEq)]
struct SignUp {
    name: String,
    email: String,
    phone: String,
    born: String,
}

/// The fields of `entry` that are not valid.
fn problems(entry: &SignUp) -> Vec<String> {
    let mut found: Vec<String> = Vec::new();
    if !EMAIL.is_match(&entry.email) {
        found.push("email".to_string());
    }
    if !PHONE.is_match(&entry.phone) {
        found.push("phone".to_string());
    }
    if let Some(parts) = DATE.captures(&entry.born) {
        let month = parts
            .get(2)
            .map_or("", |group| group.as_str())
            .parse::<i64>()
            .unwrap_or(0);
        if month < 1 || month > 12 {
            found.push("born".to_string());
        }
    } else {
        found.push("born".to_string());
    }
    found
}

fn main() {
    let entries = vec![
        SignUp {
            name: "Ada   Lovelace".to_string(),
            email: "ada@example.org".to_string(),
            phone: "+44 20 7946 0958".to_string(),
            born: "1815-12-10".to_string(),
        },
        SignUp {
            name: "Bob".to_string(),
            email: "bob@".to_string(),
            phone: "12".to_string(),
            born: "1990-13-01".to_string(),
        },
    ];
    for entry in entries {
        let name = REGEX_1.replace_all(&entry.name, " ");
        let found = problems(&entry);
        let status = if found.is_empty() {
            "ok".to_string()
        } else {
            format!("check {}", found.join(", "))
        };
        println!("{name:<14} {status}");
    }

    let greetings: Vec<&str> = REGEX_2
        .find_iter("Hello, HELLO, hello!")
        .map(|found| found.as_str())
        .collect();
    println!("{} greetings", greetings.len());
}
