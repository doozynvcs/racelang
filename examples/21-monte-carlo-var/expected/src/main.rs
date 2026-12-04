// Written by hand: the Rust that the compiler must emit for main.race.

//! Monte Carlo Value-at-Risk: a reproducible random generator, normal samples, a parallel pipeline
//! that spreads a million scenarios over every core, sorting the losses.

use rayon::prelude::*;
use std::f64::consts::PI;
use std::time::Instant;

const CHUNKS: i64 = 64;
const SCENARIOS_PER_CHUNK: i64 = 15_625;

/// xorshift64*: small, fast and reproducible. Not for cryptography.
#[derive(Debug, Clone)]
struct Rng {
    state: u64,
}

impl Rng {
    fn seeded(seed: u64) -> Rng {
        Rng { state: seed }
    }

    fn next_float(&mut self) -> f64 {
        self.state ^= self.state >> 12;
        self.state ^= self.state << 25;
        self.state ^= self.state >> 27;
        let bits = self.state.wrapping_mul(0x2545F4914F6CDD1D) >> 11;
        bits as f64 / 9_007_199_254_740_992.0
    }

    /// Standard normal sample (Box-Muller transform).
    fn normal(&mut self) -> f64 {
        let u1 = self.next_float().max(1e-12);
        let u2 = self.next_float();
        (-2.0 * u1.ln()).sqrt() * (2.0 * PI * u2).cos()
    }
}

#[derive(Debug, Clone, PartialEq)]
struct Position {
    name: String,
    value: f64,
    daily_volatility: f64,
}

/// Losses of one chunk of scenarios. Each chunk has its own seed, so the result does not depend on
/// how the chunks are spread over the cores.
fn simulate(portfolio: &[Position], chunk: i64) -> Vec<f64> {
    let mut rng = Rng::seeded(0x9E3779B97F4A7C15 ^ (chunk + 1) as u64);
    let mut losses: Vec<f64> = Vec::new();
    for _ in 0..SCENARIOS_PER_CHUNK {
        let mut pnl: f64 = 0.0;
        for position in portfolio {
            pnl += position.value * position.daily_volatility * rng.normal();
        }
        losses.push(-pnl);
    }
    losses
}

fn main() {
    let portfolio = vec![
        Position {
            name: "Equities EU".to_string(),
            value: 4_000_000.0,
            daily_volatility: 0.012,
        },
        Position {
            name: "Equities US".to_string(),
            value: 3_500_000.0,
            daily_volatility: 0.011,
        },
        Position {
            name: "Corporate bonds".to_string(),
            value: 2_000_000.0,
            daily_volatility: 0.004,
        },
        Position {
            name: "Gold".to_string(),
            value: 500_000.0,
            daily_volatility: 0.009,
        },
    ];
    for position in &portfolio {
        println!(
            "{:<16} {:>12.0} EUR  vol {:.1}%",
            position.name,
            position.value,
            position.daily_volatility * 100.0
        );
    }

    let start = Instant::now();
    let mut losses: Vec<f64> = (0..CHUNKS)
        .into_par_iter()
        .flat_map_iter(|chunk| simulate(&portfolio, chunk))
        .collect();
    losses.sort_by(|a, b| a.total_cmp(b));
    let cutoff = (losses.len() as f64 * 0.99) as i64;
    let tail = &losses[race_std::bound(cutoff, losses.len())..];
    let expected_shortfall = tail.iter().sum::<f64>() / tail.len() as f64;
    println!(
        "1-day VaR 99%:      {:>12.0} EUR",
        race_std::item(&losses, cutoff)
    );
    println!("Expected shortfall: {expected_shortfall:>12.0} EUR");
    println!(
        "{} scenarios in {} ms",
        losses.len(),
        start.elapsed().as_millis()
    );
}
