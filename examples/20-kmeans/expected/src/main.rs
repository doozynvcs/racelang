// Written by hand: the Rust that the compiler must emit for main.race.

//! K-means clustering of delivery stops into depots: tuples, early exit with `break`, iterative
//! refinement.

#[derive(Debug, Clone, Copy, PartialEq)]
struct Point {
    x: f64,
    y: f64,
}

impl Point {
    fn distance2(self, other: Point) -> f64 {
        (self.x - other.x).powi(2) + (self.y - other.y).powi(2)
    }
}

fn nearest(point: Point, centers: &[Point]) -> i64 {
    let mut best: i64 = 0;
    for i in 1..centers.len() as i64 {
        if point.distance2(centers[i as usize]) < point.distance2(centers[best as usize]) {
            best = i;
        }
    }
    best
}

fn kmeans(points: &[Point], k: i64, max_iterations: i64) -> (Vec<Point>, Vec<i64>) {
    let mut centers: Vec<Point> = Vec::new();
    for c in 0..k {
        centers.push(*race_std::item(points, c * points.len() as i64 / k));
    }
    let mut labels = vec![-1; points.len()];
    for iteration in 1..max_iterations + 1 {
        let mut changed = false;
        for (i, &point) in points.iter().enumerate() {
            let label = nearest(point, &centers);
            if label != labels[i] {
                labels[i] = label;
                changed = true;
            }
        }
        if !changed {
            println!("converged after {iteration} iterations");
            break;
        }
        let mut sums: Vec<(f64, f64, i64)> = vec![(0.0, 0.0, 0); k as usize];
        for (i, &point) in points.iter().enumerate() {
            let (sx, sy, n) = *race_std::item(&sums, labels[i]);
            *race_std::item_mut(&mut sums, labels[i]) = (sx + point.x, sy + point.y, n + 1);
        }
        for c in 0..k {
            let (sx, sy, n) = sums[c as usize];
            if n > 0 {
                centers[c as usize] = Point {
                    x: sx / n as f64,
                    y: sy / n as f64,
                };
            }
        }
    }
    (centers, labels)
}

fn main() {
    let stops = vec![
        Point { x: 2.0, y: 3.1 },
        Point { x: 2.4, y: 2.8 },
        Point { x: 1.9, y: 3.5 },
        Point { x: 8.1, y: 8.4 },
        Point { x: 7.7, y: 8.9 },
        Point { x: 8.4, y: 7.9 },
        Point { x: 4.9, y: 1.2 },
        Point { x: 5.3, y: 0.8 },
        Point { x: 5.1, y: 1.6 },
        Point { x: 2.2, y: 3.0 },
    ];
    let (depots, labels) = kmeans(&stops, 3, 20);
    for (c, depot) in depots.into_iter().enumerate() {
        let served = labels.iter().filter(|&&label| label == c as i64).count();
        println!(
            "depot {c}: ({:.2}, {:.2}) serves {served} stops",
            depot.x, depot.y
        );
    }
}
