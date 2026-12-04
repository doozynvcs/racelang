// Written by hand: the Rust that the compiler must emit for main.race.

//! Sales report from a CSV file: parsing and validation, aggregation by region, sorting,
//! percentages, and a `parallel` block that computes two independent results at the same time.

use race_std::{At, Failure};
use std::collections::HashMap;
use std::fs;

#[derive(Debug, Clone, PartialEq)]
struct Sale {
    region: String,
    product: String,
    units: i64,
    unit_price: f64,
}

impl Sale {
    fn revenue(&self) -> f64 {
        self.units as f64 * self.unit_price
    }
}

fn parse_sale(line: &str) -> Option<Sale> {
    let fields: Vec<&str> = line.split(',').collect();
    if fields.len() != 4 {
        return None;
    }
    if let Ok(units) = fields[2].trim().parse::<i64>()
        && let Ok(price) = fields[3].trim().parse::<f64>()
    {
        return Some(Sale {
            region: fields[0].trim().to_string(),
            product: fields[1].trim().to_string(),
            units,
            unit_price: price,
        });
    }
    None
}

fn revenue_by_region(sales: &[Sale]) -> HashMap<String, f64> {
    let mut totals: HashMap<String, f64> = HashMap::new();
    for sale in sales {
        *totals.entry(sale.region.clone()).or_default() += sale.revenue();
    }
    totals
}

fn main() {
    if let Err(err) = __race_main() {
        race_std::report(&err);
        std::process::exit(1);
    }
}

fn __race_main() -> Result<(), Failure> {
    let content = fs::read_to_string("sales.csv").at("main (main.race:29)")?;
    let mut sales: Vec<Sale> = Vec::new();
    let mut rejected: i64 = 0;
    for line in content.lines().skip(1) {
        match parse_sale(line) {
            Some(sale) => sales.push(sale),
            None => rejected += 1,
        }
    }

    let (by_region, total) = std::thread::scope(|s| {
        let by_region = s.spawn(|| revenue_by_region(&sales));
        let total = s.spawn(|| sales.iter().map(|sale| sale.revenue()).sum::<f64>());
        (by_region.join().unwrap(), total.join().unwrap())
    });

    println!("{} sales, {rejected} rejected line(s)", sales.len());
    let mut regions: Vec<(&String, &f64)> = by_region.iter().collect();
    regions.sort_by(|a, b| a.0.cmp(b.0));
    for (region, revenue) in regions {
        let share = *revenue / total * 100.0;
        println!("{region:<8} {revenue:>10.2} {share:>5.1}%");
    }
    println!("TOTAL    {total:>10.2}");

    if let Some(best) = sales
        .iter()
        .max_by(|a, b| a.revenue().total_cmp(&b.revenue()))
    {
        println!(
            "Best sale: {} x {} in {}",
            best.units, best.product, best.region
        );
    }
    Ok(())
}
