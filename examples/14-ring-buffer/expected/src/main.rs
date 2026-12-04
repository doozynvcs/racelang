// Written by hand: the Rust that the compiler must emit for main.race.

//! Telemetry smoothing with a generic ring buffer: a generic class, a `readonly` field, a
//! constructor and spike detection.

#[derive(Debug, Clone)]
struct RingBuffer<T> {
    items: Vec<T>,
    capacity: i64,
    next: i64,
}

impl<T: Clone> RingBuffer<T> {
    fn new(capacity: i64) -> RingBuffer<T> {
        RingBuffer {
            items: Vec::new(),
            capacity,
            next: 0,
        }
    }

    fn push(&mut self, item: T) {
        if (self.items.len() as i64) < self.capacity {
            self.items.push(item);
        } else {
            self.items[self.next as usize] = item;
        }
        self.next = (self.next + 1) % self.capacity;
    }

    fn is_full(&self) -> bool {
        self.items.len() as i64 == self.capacity
    }

    /// Oldest element first.
    fn ordered(&self) -> Vec<T> {
        [
            &self.items[self.next as usize..],
            &self.items[..self.next as usize],
        ]
        .concat()
    }
}

fn mean(values: &[f64]) -> f64 {
    values.iter().sum::<f64>() / values.len() as f64
}

fn std_dev(values: &[f64]) -> f64 {
    let m = mean(values);
    let variance = values.iter().map(|v| (v - m).powi(2)).sum::<f64>() / values.len() as f64;
    variance.sqrt()
}

fn main() {
    let readings = vec![
        20.1, 20.3, 20.2, 20.4, 20.3, 20.5, 27.9, 20.4, 20.6, 20.5, 20.7, 20.6, 14.2, 20.8, 20.9,
    ];
    let mut window: RingBuffer<f64> = RingBuffer::new(5);
    for (index, value) in readings.into_iter().enumerate() {
        if window.is_full() {
            let m = mean(&window.items);
            if (value - m).abs() > 3.0 * std_dev(&window.items) + 0.5 {
                println!("t={index:>2}: spike {value:.1} (window mean {m:.2})");
                continue;
            }
        }
        window.push(value);
    }
    println!(
        "Final window: {:?}, mean {:.2}",
        window.ordered(),
        mean(&window.items)
    );

    let mut events: RingBuffer<String> = RingBuffer::new(3);
    for event in ["boot", "calibrate", "run", "pause", "run"] {
        events.push(event.to_string());
    }
    println!("Last events: {:?}", events.ordered());
}
