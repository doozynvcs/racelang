// Written by hand: the Rust that the compiler must emit for main.race.

//! Vibration analysis: Race builds the signal, numpy computes the FFT, Race finds the peaks.

use pyo3::prelude::*;
use race_std::{At, Failure};
use std::f64::consts::PI;

const SAMPLE_RATE: f64 = 1_024.0;
const SAMPLES: i64 = 1_024;

/// A motor turning at 50 Hz with a bearing defect at 157 Hz, through a Hann window.
fn signal() -> Vec<f64> {
    let mut values: Vec<f64> = Vec::new();
    for n in 0..SAMPLES {
        let t = n as f64 / SAMPLE_RATE;
        let window = 0.5 - 0.5 * (2.0 * PI * n as f64 / (SAMPLES - 1) as f64).cos();
        let motor = (2.0 * PI * 50.0 * t).sin();
        let defect = 0.3 * (2.0 * PI * 157.0 * t).sin();
        values.push(window * (motor + defect));
    }
    values
}

fn main() {
    Python::attach(|py| {
        if let Err(err) = __race_main(py) {
            race_std::report(&err);
            std::process::exit(1);
        }
    });
}

fn __race_main(py: Python<'_>) -> Result<(), Failure> {
    let np = py.import("numpy").at("use numpy (main.race:3)")?;
    let transform = np
        .getattr("fft")
        .at("main (main.race:21)")?
        .call_method1("rfft", (signal(),))
        .at("main (main.race:21)")?;
    let magnitudes: Vec<f64> = np
        .call_method1("abs", (transform,))
        .at("main (main.race:22)")?
        .call_method0("tolist")
        .at("main (main.race:22)")?
        .extract()
        .at("main (main.race:22)")?;
    let frequencies: Vec<f64> = np
        .getattr("fft")
        .at("main (main.race:23)")?
        .call_method1("rfftfreq", (SAMPLES, 1.0 / SAMPLE_RATE))
        .at("main (main.race:23)")?
        .call_method0("tolist")
        .at("main (main.race:23)")?
        .extract()
        .at("main (main.race:23)")?;

    let largest = magnitudes
        .iter()
        .copied()
        .max_by(|a, b| a.total_cmp(b))
        .unwrap_or(0.0);
    let threshold = 0.1 * largest;
    for i in 1..magnitudes.len() as i64 - 1 {
        let m = magnitudes[i as usize];
        if m > threshold && m > magnitudes[(i - 1) as usize] && m > magnitudes[(i + 1) as usize] {
            println!(
                "peak at {:>6.1} Hz, magnitude {m:.1}",
                frequencies[i as usize]
            );
        }
    }
    Ok(())
}
