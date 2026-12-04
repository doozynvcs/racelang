// Written by hand: the Rust that the compiler must emit for main.race.

//! Orbital mechanics: vector math in a record, updating list elements in place, energy
//! conservation.

use std::f64::consts::PI;

const G: f64 = 4.0 * PI * PI;

#[derive(Debug, Clone, Copy, PartialEq)]
struct Vec3 {
    x: f64,
    y: f64,
    z: f64,
}

impl Vec3 {
    fn add(self, other: Vec3) -> Vec3 {
        Vec3 {
            x: self.x + other.x,
            y: self.y + other.y,
            z: self.z + other.z,
        }
    }

    fn sub(self, other: Vec3) -> Vec3 {
        Vec3 {
            x: self.x - other.x,
            y: self.y - other.y,
            z: self.z - other.z,
        }
    }

    fn scale(self, k: f64) -> Vec3 {
        Vec3 {
            x: self.x * k,
            y: self.y * k,
            z: self.z * k,
        }
    }

    fn length(self) -> f64 {
        (self.x * self.x + self.y * self.y + self.z * self.z).sqrt()
    }
}

#[derive(Debug, Clone, PartialEq)]
struct Body {
    name: String,
    mass: f64,
    position: Vec3,
    velocity: Vec3,
}

fn energy(bodies: &[Body]) -> f64 {
    let mut total: f64 = 0.0;
    for (i, a) in bodies.iter().enumerate() {
        total += 0.5 * a.mass * a.velocity.length().powi(2);
        for b in &bodies[i + 1..] {
            total -= G * a.mass * b.mass / a.position.sub(b.position).length();
        }
    }
    total
}

fn advance(bodies: &mut [Body], dt: f64) {
    for i in 0..bodies.len() {
        for j in i + 1..bodies.len() {
            let delta = bodies[i].position.sub(bodies[j].position);
            let distance = delta.length();
            let magnitude = G * dt / (distance * distance * distance);
            let mass_i = bodies[i].mass;
            let mass_j = bodies[j].mass;
            bodies[i].velocity = bodies[i].velocity.sub(delta.scale(mass_j * magnitude));
            bodies[j].velocity = bodies[j].velocity.add(delta.scale(mass_i * magnitude));
        }
    }
    for body in bodies.iter_mut() {
        body.position = body.position.add(body.velocity.scale(dt));
    }
}

fn main() {
    let origin = Vec3 {
        x: 0.0,
        y: 0.0,
        z: 0.0,
    };
    let mut bodies = vec![
        Body {
            name: "Sun".to_string(),
            mass: 1.0,
            position: origin,
            velocity: origin,
        },
        Body {
            name: "Earth".to_string(),
            mass: 3.0e-6,
            position: Vec3 {
                x: 1.0,
                y: 0.0,
                z: 0.0,
            },
            velocity: Vec3 {
                x: 0.0,
                y: 6.2832,
                z: 0.0,
            },
        },
        Body {
            name: "Mars".to_string(),
            mass: 3.2e-7,
            position: Vec3 {
                x: 1.524,
                y: 0.0,
                z: 0.0,
            },
            velocity: Vec3 {
                x: 0.0,
                y: 5.0896,
                z: 0.0,
            },
        },
        Body {
            name: "Jupiter".to_string(),
            mass: 9.5e-4,
            position: Vec3 {
                x: 5.203,
                y: 0.0,
                z: 0.0,
            },
            velocity: Vec3 {
                x: 0.0,
                y: 2.7546,
                z: 0.0,
            },
        },
    ];
    let before = energy(&bodies);
    for _ in 0..100_000 {
        advance(&mut bodies, 0.0001);
    }
    let after = energy(&bodies);
    for body in bodies {
        println!(
            "{:<8} {:.3} AU from the origin",
            body.name,
            body.position.length()
        );
    }
    println!(
        "Relative energy drift: {:.2e}",
        ((after - before) / before).abs()
    );
}
