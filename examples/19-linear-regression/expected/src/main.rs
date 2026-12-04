// Written by hand: the Rust that the compiler must emit for main.race.

//! Least-squares linear regression: `zip` and `sum` in pipelines, a model record, forecasting.

#[derive(Debug, Clone, Copy, PartialEq)]
struct Model {
    slope: f64,
    intercept: f64,
}

impl Model {
    fn predict(self, x: f64) -> f64 {
        self.slope * x + self.intercept
    }
}

fn fit(xs: &[f64], ys: &[f64]) -> Model {
    let n = xs.len() as f64;
    let mean_x = xs.iter().sum::<f64>() / n;
    let mean_y = ys.iter().sum::<f64>() / n;
    let covariance: f64 = xs
        .iter()
        .zip(ys)
        .map(|(x, y)| (x - mean_x) * (y - mean_y))
        .sum();
    let variance: f64 = xs.iter().map(|x| (x - mean_x).powi(2)).sum();
    let slope = covariance / variance;
    Model {
        slope,
        intercept: mean_y - slope * mean_x,
    }
}

fn r_squared(model: Model, xs: &[f64], ys: &[f64]) -> f64 {
    let mean_y = ys.iter().sum::<f64>() / ys.len() as f64;
    let residual: f64 = xs
        .iter()
        .zip(ys)
        .map(|(x, y)| (y - model.predict(*x)).powi(2))
        .sum();
    let total: f64 = ys.iter().map(|y| (y - mean_y).powi(2)).sum();
    1.0 - residual / total
}

fn main() {
    let temperature = vec![12.0, 15.5, 18.1, 21.4, 24.0, 26.7, 29.3, 31.8, 33.5];
    let energy_kwh = vec![
        410.0, 452.0, 489.0, 541.0, 577.0, 623.0, 661.0, 702.0, 731.0,
    ];
    let model = fit(&temperature, &energy_kwh);
    println!(
        "energy = {:.2} x temperature + {:.1}",
        model.slope, model.intercept
    );
    println!("R² = {:.4}", r_squared(model, &temperature, &energy_kwh));
    for t in [10.0, 25.0, 38.0] {
        println!("forecast at {t:>4.1} °C: {:>6.1} kWh", model.predict(t));
    }
}
