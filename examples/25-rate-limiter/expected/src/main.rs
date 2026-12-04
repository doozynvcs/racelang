// Written by hand: the Rust that the compiler must emit for main.race.

//! API rate limiting with token buckets: one bucket per client, time-based refill, a
//! constructor and named arguments.

use std::collections::HashMap;

#[derive(Debug, Clone)]
struct TokenBucket {
    capacity: f64,
    refill_per_second: f64,
    tokens: f64,
    last_refill: f64,
}

impl TokenBucket {
    fn new(capacity: f64, refill_per_second: f64) -> TokenBucket {
        TokenBucket {
            capacity,
            refill_per_second,
            tokens: capacity,
            last_refill: 0.0,
        }
    }

    fn try_acquire(&mut self, now: f64, cost: f64) -> bool {
        let refilled = self.tokens + (now - self.last_refill) * self.refill_per_second;
        self.tokens = refilled.min(self.capacity);
        self.last_refill = now;
        if self.tokens >= cost {
            self.tokens -= cost;
            return true;
        }
        false
    }
}

fn main() {
    let requests = vec![
        (0.00, "mobile-app", 1.0),
        (0.05, "mobile-app", 1.0),
        (0.10, "mobile-app", 1.0),
        (0.12, "partner-api", 3.0),
        (0.15, "mobile-app", 1.0),
        (0.20, "mobile-app", 1.0),
        (0.30, "partner-api", 3.0),
        (1.40, "mobile-app", 1.0),
        (2.00, "partner-api", 3.0),
    ];
    let mut buckets: HashMap<String, TokenBucket> = HashMap::new();
    let mut rejected: HashMap<String, i64> = HashMap::new();
    for (now, client, cost) in requests {
        if !buckets.contains_key(client) {
            buckets.insert(client.to_string(), TokenBucket::new(4.0, 2.0));
        }
        if buckets.get_mut(client).unwrap().try_acquire(now, cost) {
            println!("t={now:.2}s {client:<12} cost {cost:.0}  allowed");
        } else {
            *rejected.entry(client.to_string()).or_default() += 1;
            println!("t={now:.2}s {client:<12} cost {cost:.0}  429 Too Many Requests");
        }
    }
    let mut summary: Vec<(&String, &i64)> = rejected.iter().collect();
    summary.sort_by(|a, b| a.0.cmp(b.0));
    for (client, count) in summary {
        println!("{client}: {count} rejected");
    }
}
