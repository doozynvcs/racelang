// Written by hand: the Rust that the compiler must emit for main.race.

//! OEE report for a production line: computed properties, functions as values, a fan-out that
//! renders the report and lists the laggards at the same time, a multi-line Markdown template.

use race_std::{At, Failure};
use std::fs;

#[derive(Debug, Clone, PartialEq)]
struct Machine {
    name: String,
    planned_hours: f64,
    uptime_hours: f64,
    ideal_units_per_hour: f64,
    units: i64,
    defects: i64,
}

impl Machine {
    fn availability(&self) -> f64 {
        self.uptime_hours / self.planned_hours
    }

    fn performance(&self) -> f64 {
        self.units as f64 / (self.uptime_hours * self.ideal_units_per_hour)
    }

    fn quality(&self) -> f64 {
        (self.units - self.defects) as f64 / self.units as f64
    }

    /// Overall Equipment Effectiveness.
    fn oee(&self) -> f64 {
        self.availability() * self.performance() * self.quality()
    }
}

fn rating(oee: f64) -> String {
    if oee >= 0.85 {
        "world class".to_string()
    } else if oee >= 0.60 {
        "acceptable".to_string()
    } else {
        "needs attention".to_string()
    }
}

fn percent(ratio: f64) -> String {
    format!("{:.1}%", ratio * 100.0)
}

fn render(site: &str, week: i64, machines: &[Machine]) -> String {
    let mut rows = String::new();
    for m in machines {
        let cells: Vec<String> = [m.availability(), m.performance(), m.quality(), m.oee()]
            .into_iter()
            .map(percent)
            .collect();
        rows += &format!(
            "| {:<8} | {} | {} |\n",
            m.name,
            cells.join(" | "),
            rating(m.oee())
        );
    }
    let average = machines.iter().map(|m| m.oee()).sum::<f64>() / machines.len() as f64;
    format!(
        "# OEE report: {site}, week {week}\n\n| Machine  | Avail. | Perf.  | Qual.  | OEE    | Rating |\n|----------|-------:|-------:|-------:|-------:|--------|\n{rows}\nSite average: **{}** ({}).",
        percent(average),
        rating(average)
    )
}

fn below_world_class(machines: &[Machine]) -> Vec<String> {
    machines
        .iter()
        .filter(|m| m.oee() < 0.85)
        .map(|m| m.name.clone())
        .collect()
}

fn main() {
    if let Err(err) = __race_main() {
        race_std::report(&err);
        std::process::exit(1);
    }
}

fn __race_main() -> Result<(), Failure> {
    let machines = vec![
        Machine {
            name: "Press-01".to_string(),
            planned_hours: 160.0,
            uptime_hours: 152.0,
            ideal_units_per_hour: 300.0,
            units: 41_800,
            defects: 380,
        },
        Machine {
            name: "CNC-04".to_string(),
            planned_hours: 160.0,
            uptime_hours: 131.5,
            ideal_units_per_hour: 25.0,
            units: 2_950,
            defects: 21,
        },
        Machine {
            name: "Weld-02".to_string(),
            planned_hours: 160.0,
            uptime_hours: 158.2,
            ideal_units_per_hour: 64.0,
            units: 9_720,
            defects: 45,
        },
        Machine {
            name: "Pack-07".to_string(),
            planned_hours: 160.0,
            uptime_hours: 120.0,
            ideal_units_per_hour: 240.0,
            units: 25_100,
            defects: 610,
        },
    ];
    let (report, laggards) = std::thread::scope(|s| {
        let report = s.spawn(|| render("Lyon plant", 47, &machines));
        let laggards = s.spawn(|| below_world_class(&machines));
        (report.join().unwrap(), laggards.join().unwrap())
    });
    fs::write("oee-report.md", &report).at("main (main.race:59)")?;
    println!("{report}");
    println!("Below world class: {}", laggards.join(", "));
    Ok(())
}
