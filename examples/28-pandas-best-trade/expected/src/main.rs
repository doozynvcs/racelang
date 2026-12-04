// Written by hand: the Rust that the compiler must emit for main.race.

//! The alpha demo: a slow Python script (original.py) rewritten almost word for word, keeping
//! pandas. pandas still reads the CSV; the double loop now runs as native code.

use pyo3::prelude::*;
use race_std::{At, Failure};

fn main() {
    Python::attach(|py| {
        if let Err(err) = __race_main(py) {
            race_std::report(&err);
            std::process::exit(1);
        }
    });
}

fn __race_main(py: Python<'_>) -> Result<(), Failure> {
    let pd = py.import("pandas").at("use pandas (main.race:4)")?;
    let prices: Vec<f64> = pd
        .call_method1("read_csv", ("trades.csv",))
        .at("main (main.race:7)")?
        .get_item("price")
        .at("main (main.race:7)")?
        .call_method0("to_list")
        .at("main (main.race:7)")?
        .extract()
        .at("main (main.race:7)")?;

    let mut best: f64 = 0.0;
    for i in 0..prices.len() {
        for j in i + 1..prices.len() {
            best = best.max(prices[j] - prices[i]);
        }
    }

    println!("Best trade: {best:?}");
    Ok(())
}
