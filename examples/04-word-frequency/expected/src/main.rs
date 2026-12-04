// Written by hand: the Rust that the compiler must emit for main.race.

//! Word frequency: reading a file, counting with a `Map`, sorting by several keys, a top-N report.

use race_std::{At, Failure};
use std::collections::HashMap;
use std::fs;

const TOP: i64 = 8;

fn count_words(content: &str) -> HashMap<String, i64> {
    let mut counts: HashMap<String, i64> = HashMap::new();
    for raw in content.split_whitespace() {
        let word = raw
            .trim_matches(|c: char| !c.is_alphabetic())
            .to_lowercase();
        if !word.is_empty() {
            *counts.entry(word).or_default() += 1;
        }
    }
    counts
}

fn main() {
    if let Err(err) = __race_main() {
        race_std::report(&err);
        std::process::exit(1);
    }
}

fn __race_main() -> Result<(), Failure> {
    let content = fs::read_to_string("speech.txt").at("main (main.race:16)")?;
    let counts = count_words(&content);

    let mut ranked: Vec<(&String, &i64)> = counts.iter().collect();
    ranked.sort_by(|a, b| (-a.1, a.0).cmp(&(-b.1, b.0)));
    println!("{} distinct words, top {TOP}:", counts.len());
    for (word, n) in ranked.into_iter().take(TOP as usize) {
        println!("{word:<10} {n:>3}");
    }
    Ok(())
}
