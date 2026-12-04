// Written by hand: the Rust that the compiler must emit for main.race.

//! Generators: a function that uses `yield` returns an `Iterator`, which computes its values one at a time, when
//! they are asked for. This one never ends: the code that reads it decides how many values it takes.

/// The Fibonacci numbers: 0, 1, 1, 2, 3, 5...
fn fibonacci() -> Fibonacci {
    Fibonacci {
        a: 0,
        b: 0,
        state: 0,
    }
}

struct Fibonacci {
    a: i64,
    b: i64,
    state: u8,
}

impl Iterator for Fibonacci {
    type Item = i64;

    fn next(&mut self) -> Option<i64> {
        loop {
            match self.state {
                0 => {
                    (self.a, self.b) = (0, 1);
                    self.state = 1;
                }
                1 => {
                    self.state = 2;
                    return Some(self.a);
                }
                2 => {
                    (self.a, self.b) = (self.b, self.a + self.b);
                    self.state = 1;
                }
                _ => return None,
            }
        }
    }
}

fn main() {
    println!(
        "The first ten Fibonacci numbers: {:?}",
        fibonacci().take(10).collect::<Vec<_>>()
    );
    println!(
        "The first one above a thousand: {}",
        fibonacci().find(|&n| n > 1000).unwrap_or_default()
    );

    let mut even_sum: i64 = 0;
    for n in fibonacci() {
        if n > 4_000_000 {
            break;
        }
        if n % 2 == 0 {
            even_sum += n;
        }
    }
    println!("Sum of the even ones below four million: {even_sum}");
}
