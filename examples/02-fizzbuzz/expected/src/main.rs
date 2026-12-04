// Written by hand: the Rust that the compiler must emit for main.race.

//! FizzBuzz: `range`, tuple and literal patterns, the conditional expression.

fn label(n: i64) -> String {
    match (n % 3, n % 5) {
        (0, 0) => "FizzBuzz".to_string(),
        (0, _) => "Fizz".to_string(),
        (_, 0) => "Buzz".to_string(),
        _ => n.to_string(),
    }
}

fn main() {
    for n in 1..16 {
        println!("{}", label(n));
    }

    let mut fizz_count: i64 = 0;
    for n in 1..101 {
        fizz_count += if label(n) == "Fizz" { 1 } else { 0 };
    }
    println!("\"Fizz\" appears {fizz_count} times up to 100.");
}
