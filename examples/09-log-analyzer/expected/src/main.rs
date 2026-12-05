// Written by hand: the Rust that the compiler must emit for main.race.

//! Web server log analysis: parsing lines into structs, `range` patterns, counters, percentiles.

use race_std::{At, Failure};
use std::collections::HashMap;
use std::fs;

#[derive(Debug, Clone, PartialEq)]
struct Request {
    ip: String,
    path: String,
    status: i64,
    millis: i64,
}

fn parse(line: &str) -> Option<Request> {
    let parts: Vec<&str> = line.split_whitespace().collect();
    if parts.len() != 5 || !parts[4].ends_with("ms") {
        return None;
    }
    match (
        parts[3].parse::<i64>(),
        parts[4].trim_end_matches("ms").parse::<i64>(),
    ) {
        (Ok(status), Ok(millis)) => Some(Request {
            ip: parts[0].to_string(),
            path: parts[2].to_string(),
            status,
            millis,
        }),
        _ => None,
    }
}

fn status_kind(status: i64) -> String {
    match status {
        200..300 => "success".to_string(),
        300..400 => "redirect".to_string(),
        400..500 => "client error".to_string(),
        500..600 => "server error".to_string(),
        _ => "other".to_string(),
    }
}

fn percentile(sorted: &[i64], p: f64) -> i64 {
    *race_std::item(sorted, ((sorted.len() as i64 - 1) as f64 * p) as i64)
}

fn main() {
    if let Err(err) = __race_main() {
        race_std::report(&err);
        std::process::exit(1);
    }
}

fn __race_main() -> Result<(), Failure> {
    let content = fs::read_to_string("access.log").at("main (main.race:32)")?;
    let requests: Vec<Request> = content.lines().filter_map(parse).collect();
    let mut by_kind: HashMap<String, i64> = HashMap::new();
    let mut hits: HashMap<String, i64> = HashMap::new();
    let mut slow_paths: Vec<String> = Vec::new();
    for request in &requests {
        *by_kind.entry(status_kind(request.status)).or_default() += 1;
        *hits.entry(request.ip.clone()).or_default() += 1;
        if request.millis > 500 && !slow_paths.contains(&request.path) {
            slow_paths.push(request.path.clone());
        }
    }

    let errors = requests
        .iter()
        .filter(|r| status_kind(r.status) == "server error")
        .count();
    let error_rate = errors as f64 / requests.len() as f64 * 100.0;
    println!(
        "{} requests, {errors} server errors ({error_rate:.1}%)",
        requests.len()
    );

    let mut kinds: Vec<(&String, &i64)> = by_kind.iter().collect();
    kinds.sort_by(|a, b| a.0.cmp(b.0));
    for (kind, n) in kinds {
        println!("  {kind:<13} {n:>3}");
    }

    let mut latencies: Vec<i64> = requests.iter().map(|r| r.millis).collect();
    latencies.sort();
    let p50 = percentile(&latencies, 0.50);
    let p95 = percentile(&latencies, 0.95);
    println!("Latency p50 {p50} ms, p95 {p95} ms");
    if p95 > 1000 {
        println!("SLO breached");
    } else if p95 > 300 {
        println!("SLO at risk");
    } else {
        println!("SLO met");
    }
    println!("Slow endpoints: {}", slow_paths.join(", "));

    let mut top: Vec<(&String, &i64)> = hits.iter().collect();
    top.sort_by(|a, b| (-a.1, a.0).cmp(&(-b.1, b.0)));
    for (ip, n) in top.into_iter().take(3) {
        println!("  {ip:<15} {n:>3} requests");
    }
    Ok(())
}
