// Written by hand: the Rust that the compiler must emit for main.race.

//! Industrial sensors behind a common interface: dynamic dispatch, default methods, a parallel
//! pipeline that keeps the order of its results, and a parallel scan that counts readings
//! atomically and collects alarms under a lock.

use rayon::prelude::*;
use std::collections::HashMap;
use std::sync::RwLock;
use std::sync::atomic::{AtomicI64, Ordering};

trait Sensor: Send + Sync {
    fn tag(&self) -> String;
    fn value(&self) -> f64;
    fn unit(&self) -> String;

    fn in_range(&self, low: f64, high: f64) -> bool {
        let reading = self.value();
        reading >= low && reading <= high
    }
}

#[derive(Debug, Clone)]
struct Thermocouple {
    name: String,
    millivolts: f64,
}

impl Sensor for Thermocouple {
    fn tag(&self) -> String {
        self.name.clone()
    }

    fn value(&self) -> f64 {
        self.millivolts * 24.4
    }

    fn unit(&self) -> String {
        "°C".to_string()
    }
}

#[derive(Debug, Clone)]
struct PressureGauge {
    name: String,
    raw: i64,
    full_scale_bar: f64,
}

impl Sensor for PressureGauge {
    fn tag(&self) -> String {
        self.name.clone()
    }

    fn value(&self) -> f64 {
        self.raw as f64 / 4095.0 * self.full_scale_bar
    }

    fn unit(&self) -> String {
        "bar".to_string()
    }
}

#[derive(Debug, Clone)]
struct FlowMeter {
    name: String,
    pulses: i64,
    pulses_per_liter: f64,
    seconds: f64,
}

impl Sensor for FlowMeter {
    fn tag(&self) -> String {
        self.name.clone()
    }

    fn value(&self) -> f64 {
        self.pulses as f64 / self.pulses_per_liter / self.seconds * 60.0
    }

    fn unit(&self) -> String {
        "L/min".to_string()
    }
}

/// Alarms raised by a scan. Many tasks write to it at the same time.
#[derive(Debug)]
struct AlarmLog {
    tags: RwLock<Vec<String>>,
    checked: AtomicI64,
}

impl AlarmLog {
    fn scan(&self, sensors: &[Box<dyn Sensor>], limits: &HashMap<String, (f64, f64)>) {
        sensors.par_iter().for_each(|sensor| {
            self.checked.fetch_add(1, Ordering::SeqCst);
            let (low, high) = limits[&sensor.unit()];
            if !sensor.in_range(low, high) {
                let mut tags = self.tags.write().unwrap();
                tags.push(sensor.tag());
            }
        });
    }

    fn summary(&self) -> String {
        let tags = self.tags.read().unwrap();
        let mut sorted_tags = tags.clone();
        sorted_tags.sort();
        format!(
            "{} alarm(s) on {} sensors: {}",
            tags.len(),
            self.checked.load(Ordering::SeqCst),
            sorted_tags.join(", ")
        )
    }
}

fn status_line(sensor: &dyn Sensor, limits: &HashMap<String, (f64, f64)>) -> String {
    let (low, high) = limits[&sensor.unit()];
    let status = if sensor.in_range(low, high) {
        "ok"
    } else {
        "ALARM"
    };
    format!(
        "{:<8} {:>8.2} {:<6} {status}",
        sensor.tag(),
        sensor.value(),
        sensor.unit()
    )
}

fn main() {
    let sensors: Vec<Box<dyn Sensor>> = vec![
        Box::new(Thermocouple {
            name: "TT-101".to_string(),
            millivolts: 3.1,
        }),
        Box::new(Thermocouple {
            name: "TT-102".to_string(),
            millivolts: 17.2,
        }),
        Box::new(PressureGauge {
            name: "PT-201".to_string(),
            raw: 2_870,
            full_scale_bar: 10.0,
        }),
        Box::new(FlowMeter {
            name: "FT-301".to_string(),
            pulses: 5_400,
            pulses_per_liter: 450.0,
            seconds: 30.0,
        }),
    ];
    let limits = HashMap::from([
        ("°C".to_string(), (0.0, 350.0)),
        ("bar".to_string(), (1.0, 8.0)),
        ("L/min".to_string(), (10.0, 30.0)),
    ]);

    let lines: Vec<String> = sensors
        .par_iter()
        .map(|sensor| status_line(sensor.as_ref(), &limits))
        .collect();
    for line in &lines {
        println!("{line}");
    }

    let log = AlarmLog {
        tags: RwLock::new(Vec::new()),
        checked: AtomicI64::new(0),
    };
    log.scan(&sensors, &limits);
    println!("{}", log.summary());
}
