// Written by hand: the Rust that the compiler must emit for main.race.

//! Loan amortization: floating-point math, the `**` operator, default and named arguments, format
//! specs, and a `record` for rows that never change.

#[derive(Debug, Clone, Copy, PartialEq)]
struct Payment {
    month: i64,
    interest: f64,
    principal: f64,
    balance: f64,
}

fn monthly_payment(principal: f64, annual_rate: f64, years: i64) -> f64 {
    let r = annual_rate / 12.0;
    let n = years * 12;
    principal * r / (1.0 - (1.0 + r).powi(-n as i32))
}

fn schedule(principal: f64, annual_rate: f64, years: i64) -> Vec<Payment> {
    let payment = monthly_payment(principal, annual_rate, years);
    let mut balance = principal;
    let mut rows: Vec<Payment> = Vec::new();
    for month in 1..years * 12 + 1 {
        let interest = balance * annual_rate / 12.0;
        let principal_part = payment - interest;
        balance -= principal_part;
        rows.push(Payment {
            month,
            interest,
            principal: principal_part,
            balance: balance.max(0.0),
        });
    }
    rows
}

fn main() {
    let principal: f64 = 250_000.0;
    let rate: f64 = 0.035;
    let rows = schedule(principal, rate, 25);
    let payment = monthly_payment(principal, rate, 25);
    println!("Monthly payment: {payment:.2}");
    println!("Month   Interest  Principal      Balance");
    for row in &rows {
        if row.month <= 3 || row.month % 60 == 0 {
            println!(
                "{:>5} {:>10.2} {:>10.2} {:>12.2}",
                row.month, row.interest, row.principal, row.balance
            );
        }
    }
    let total_interest: f64 = rows.iter().map(|row| row.interest).sum();
    println!("Total interest over 25 years: {total_interest:.2}");
}
