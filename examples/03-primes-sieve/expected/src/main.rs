// Written by hand: the Rust that the compiler must emit for main.race.

//! Sieve of Eratosthenes: a tight loop over a `bool[]`, timed with `std.time`.
//! The same loop takes seconds in CPython; compiled Race takes milliseconds.

use std::time::Instant;

fn sieve(limit: i64) -> Vec<i64> {
    let mut is_prime = vec![true; (limit + 1) as usize];
    is_prime[0] = false;
    is_prime[1] = false;
    let mut i: i64 = 2;
    while i * i <= limit {
        if is_prime[i as usize] {
            let mut multiple = i * i;
            while multiple <= limit {
                is_prime[multiple as usize] = false;
                multiple += i;
            }
        }
        i += 1;
    }

    let mut primes: Vec<i64> = Vec::new();
    for n in 0..limit + 1 {
        if is_prime[n as usize] {
            primes.push(n);
        }
    }
    primes
}

fn main() {
    let start = Instant::now();
    let primes = sieve(10_000_000);
    let elapsed = start.elapsed();
    println!("{} primes below 10 million", primes.len());
    println!("Largest: {}", primes.last().copied().unwrap_or(0));
    println!("Time: {} ms", elapsed.as_millis());
}
