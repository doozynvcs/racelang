// Written by hand: the Rust that the compiler must emit for main.race.

//! Image processing on raw pixels: `u8[]` buffers, a box blur, edge detection, binary PGM output.

use race_std::{At, Failure};
use std::fs;
use std::time::Instant;

const SIZE: i64 = 512;

fn generate() -> Vec<u8> {
    let mut pixels: Vec<u8> = vec![0; (SIZE * SIZE) as usize];
    for y in 0..SIZE {
        for x in 0..SIZE {
            let dx = x - SIZE / 2;
            let dy = y - SIZE / 2;
            let inside = dx * dx + dy * dy < 150 * 150;
            let stripe = (x / 32 + y / 32) % 2 == 0;
            pixels[(y * SIZE + x) as usize] = if inside {
                230
            } else if stripe {
                90
            } else {
                40
            };
        }
    }
    pixels
}

fn at(pixels: &[u8], x: i64, y: i64) -> i64 {
    *race_std::item(pixels, y * SIZE + x) as i64
}

fn box_blur(source: &[u8], radius: i64) -> Vec<u8> {
    let mut target: Vec<u8> = vec![0; source.len()];
    for y in 0..SIZE {
        for x in 0..SIZE {
            let mut sum: i64 = 0;
            let mut count: i64 = 0;
            for ny in (y - radius).max(0)..(y + radius + 1).min(SIZE) {
                for nx in (x - radius).max(0)..(x + radius + 1).min(SIZE) {
                    sum += at(source, nx, ny);
                    count += 1;
                }
            }
            target[(y * SIZE + x) as usize] = (sum / count) as u8;
        }
    }
    target
}

fn edges(source: &[u8]) -> Vec<u8> {
    let mut target: Vec<u8> = vec![0; source.len()];
    for y in 1..SIZE - 1 {
        for x in 1..SIZE - 1 {
            let gx = at(source, x + 1, y) - at(source, x - 1, y);
            let gy = at(source, x, y + 1) - at(source, x, y - 1);
            target[(y * SIZE + x) as usize] = (gx.abs() + gy.abs()).min(255) as u8;
        }
    }
    target
}

fn save_pgm(path: &str, pixels: &[u8]) -> Result<(), Failure> {
    let mut bytes = format!("P5\n{SIZE} {SIZE}\n255\n").into_bytes();
    bytes.extend_from_slice(pixels);
    fs::write(path, bytes).at("save_pgm (main.race:47)")?;
    Ok(())
}

fn main() {
    if let Err(err) = __race_main() {
        race_std::report(&err);
        std::process::exit(1);
    }
}

fn __race_main() -> Result<(), Failure> {
    let start = Instant::now();
    let image = generate();
    let blurred = box_blur(&image, 4);
    let outline = edges(&blurred);
    println!(
        "Processed {SIZE}x{SIZE} pixels in {} ms",
        start.elapsed().as_millis()
    );
    save_pgm("blurred.pgm", &blurred).at("main (main.race:55)")?;
    save_pgm("edges.pgm", &outline).at("main (main.race:56)")?;
    println!(
        "Edge pixels: {}",
        outline.iter().filter(|&&p| p > 24).count()
    );
    Ok(())
}
