// Written by hand: the Rust that the compiler must emit for main.race.

//! 2D heat diffusion with explicit finite differences: flat grids, nested loops, raw speed.

use std::time::Instant;

const WIDTH: i64 = 64;
const HEIGHT: i64 = 64;
const ALPHA: f64 = 0.24;

fn index(x: i64, y: i64) -> i64 {
    y * WIDTH + x
}

fn step(current: &[f64], next: &mut [f64]) {
    for y in 1..HEIGHT - 1 {
        for x in 1..WIDTH - 1 {
            let center = current[index(x, y) as usize];
            let neighbors = current[index(x - 1, y) as usize]
                + current[index(x + 1, y) as usize]
                + current[index(x, y - 1) as usize]
                + current[index(x, y + 1) as usize];
            next[index(x, y) as usize] = center + ALPHA * (neighbors - 4.0 * center);
        }
    }
}

fn main() {
    let mut grid = vec![20.0; (WIDTH * HEIGHT) as usize];
    for y in 0..HEIGHT {
        grid[index(0, y) as usize] = 200.0;
        grid[index(WIDTH - 1, y) as usize] = 5.0;
    }
    let mut buffer = grid.clone();
    let start = Instant::now();
    for _ in 0..5_000 {
        step(&grid, &mut buffer);
        (grid, buffer) = (buffer, grid);
    }
    println!(
        "5000 steps on a {WIDTH}x{HEIGHT} grid in {} ms",
        start.elapsed().as_millis()
    );

    let mut profile = String::new();
    for x in (0..WIDTH).step_by(8) {
        profile += &format!("{:6.1}", grid[index(x, HEIGHT / 2) as usize]);
    }
    println!("Middle row: {profile}");
}
