// Written by hand: the Rust that the compiler must emit for main.race.

//! The smallest Race program: a constant, a function, a loop and string interpolation.

const LANGUAGE: &str = "Race";

fn greet(name: &str) -> String {
    format!("Hello, {name}! Welcome to {LANGUAGE}.")
}

fn main() {
    let names = vec!["Ada", "Linus", "Grace"];
    for name in &names {
        println!("{}", greet(name));
    }
    println!("{} people greeted.", names.len());
}
