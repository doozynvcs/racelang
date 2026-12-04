// Written by hand: the Rust that the compiler must emit for main.race.

//! Batching with a generator: orders leave for the warehouse in groups of a fixed size, the last group taking what
//! is left. Each group is cut only when the loop asks for it.

#[derive(Debug, Clone, Copy, PartialEq)]
struct Order {
    id: i64,
    weight_kg: f64,
}

/// The orders in groups of `size`, in their order; the last group may be smaller.
fn batches(orders: Vec<Order>, size: i64) -> Batches {
    Batches {
        orders,
        size,
        start: 0,
        state: 0,
    }
}

struct Batches {
    orders: Vec<Order>,
    size: i64,
    start: i64,
    state: u8,
}

impl Iterator for Batches {
    type Item = Vec<Order>;

    fn next(&mut self) -> Option<Vec<Order>> {
        loop {
            match self.state {
                0 => {
                    self.start = 0;
                    self.state = 1;
                }
                1 => {
                    if self.start >= self.orders.len() as i64 {
                        self.state = 3;
                        continue;
                    }
                    let end = (self.start + self.size).min(self.orders.len() as i64);
                    self.state = 2;
                    return Some(
                        self.orders[race_std::bound(self.start, self.orders.len())
                            ..race_std::bound(end, self.orders.len())]
                            .to_vec(),
                    );
                }
                2 => {
                    self.start += self.size;
                    self.state = 1;
                }
                _ => return None,
            }
        }
    }
}

fn main() {
    let orders: Vec<Order> = (1..11)
        .map(|id| Order {
            id,
            weight_kg: 1.5 * id as f64,
        })
        .collect();
    for (number, batch) in batches(orders, 4).enumerate() {
        let weight = batch.iter().map(|order| order.weight_kg).sum::<f64>();
        println!(
            "Batch {}: orders {:?}, {weight:.1} kg",
            number + 1,
            batch.iter().map(|order| order.id).collect::<Vec<_>>()
        );
    }
}
