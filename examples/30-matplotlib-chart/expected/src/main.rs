// Written by hand: the Rust that the compiler must emit for main.race.

//! Native simulation, Python plotting: Race computes step responses, matplotlib draws the chart.

use pyo3::prelude::*;
use pyo3::types::IntoPyDict;
use race_std::{At, Failure};
use std::f64::consts::PI;

/// Unit step response of x'' + 2ζω x' + ω² x = ω², by semi-implicit Euler integration.
fn step_response(damping: f64, natural_hz: f64, seconds: f64, dt: f64) -> (Vec<f64>, Vec<f64>) {
    let omega = 2.0 * PI * natural_hz;
    let mut position: f64 = 0.0;
    let mut velocity: f64 = 0.0;
    let mut times: Vec<f64> = Vec::new();
    let mut values: Vec<f64> = Vec::new();
    let mut t: f64 = 0.0;
    while t <= seconds {
        times.push(t);
        values.push(position);
        let acceleration = omega * omega * (1.0 - position) - 2.0 * damping * omega * velocity;
        velocity += acceleration * dt;
        position += velocity * dt;
        t += dt;
    }
    (times, values)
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
    let plt = py
        .import("matplotlib.pyplot")
        .at("use matplotlib.pyplot (main.race:3)")?;
    plt.call_method(
        "figure",
        (),
        Some(
            &[("figsize", (8, 4))]
                .into_py_dict(py)
                .at("main (main.race:24)")?,
        ),
    )
    .at("main (main.race:24)")?;
    for damping in [0.2, 0.5, 1.0] {
        let (times, values) = step_response(damping, 2.0, 3.0, 0.001);
        let peak = values
            .iter()
            .copied()
            .max_by(|a, b| a.total_cmp(b))
            .unwrap_or(1.0);
        let overshoot = (peak - 1.0).max(0.0) * 100.0;
        println!("damping {damping:?}: overshoot {overshoot:.1}%");
        plt.call_method(
            "plot",
            (times, values),
            Some(
                &[("label", format!("ζ = {damping:?}"))]
                    .into_py_dict(py)
                    .at("main (main.race:30)")?,
            ),
        )
        .at("main (main.race:30)")?;
    }
    plt.call_method1("xlabel", ("time (s)",))
        .at("main (main.race:31)")?;
    plt.call_method1("ylabel", ("position",))
        .at("main (main.race:32)")?;
    plt.call_method1("title", ("Step response of a second-order system",))
        .at("main (main.race:33)")?;
    plt.call_method0("legend").at("main (main.race:34)")?;
    plt.call_method1("grid", (true,))
        .at("main (main.race:35)")?;
    plt.call_method(
        "savefig",
        ("step-response.png",),
        Some(&[("dpi", 150)].into_py_dict(py).at("main (main.race:36)")?),
    )
    .at("main (main.race:36)")?;
    println!("Saved step-response.png");
    Ok(())
}
