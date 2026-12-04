// Written by hand: the Rust that the compiler must emit for main.race.

//! Order lifecycle as a state machine: a class that owns its state, enums with data, matching on
//! (state, event), guards and errors.

use race_std::{Error, ErrorClass, Failure};
use std::fmt;

#[derive(Debug, Clone, PartialEq)]
enum State {
    Created,
    Paid { amount_cents: i64 },
    Shipped { tracking: String },
    Delivered,
    Cancelled { reason: String },
}

#[derive(Debug, Clone, PartialEq)]
enum Event {
    Pay { amount_cents: i64 },
    Ship { tracking: String },
    Deliver,
    Cancel { reason: String },
}

struct TransitionError {
    base: Error,
}

impl fmt::Display for TransitionError {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        f.write_str(self.message_or("TransitionError"))
    }
}

race_std::error_class!(TransitionError);

struct NotAllowed {
    base: TransitionError,
    state: String,
    event: String,
}

impl fmt::Display for NotAllowed {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        write!(
            f,
            "{} is not allowed in the state {}",
            self.event, self.state
        )
    }
}

race_std::error_class!(NotAllowed);

struct WrongAmount {
    base: TransitionError,
    expected: i64,
    received: i64,
}

impl fmt::Display for WrongAmount {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        write!(
            f,
            "wrong amount: {} cents instead of {}",
            self.received, self.expected
        )
    }
}

race_std::error_class!(WrongAmount);

#[derive(Debug, Clone)]
struct Order {
    id: i64,
    total_cents: i64,
    state: State,
    history: Vec<String>,
}

impl Order {
    fn apply(&mut self, event: Event) -> Result<(), Failure> {
        let next = match (&self.state, event) {
            (State::Created, Event::Pay { amount_cents }) if amount_cents == self.total_cents => {
                State::Paid { amount_cents }
            }
            (State::Created, Event::Pay { amount_cents }) => {
                return Err(Failure::from(WrongAmount {
                    base: TransitionError {
                        base: Error::new(String::new(), None),
                    },
                    expected: self.total_cents,
                    received: amount_cents,
                })
                .at("Order.apply (main.race:39)"));
            }
            (State::Paid { .. }, Event::Ship { tracking }) => State::Shipped { tracking },
            (State::Shipped { .. }, Event::Deliver) => State::Delivered,
            (State::Created, Event::Cancel { reason })
            | (State::Paid { .. }, Event::Cancel { reason }) => State::Cancelled { reason },
            (current, received) => {
                return Err(Failure::from(NotAllowed {
                    base: TransitionError {
                        base: Error::new(String::new(), None),
                    },
                    state: format!("{current:?}"),
                    event: format!("{received:?}"),
                })
                .at("Order.apply (main.race:43)"));
            }
        };
        self.history.push(format!("{:?} -> {:?}", self.state, next));
        self.state = next;
        Ok(())
    }
}

fn main() {
    let mut order = Order {
        id: 1042,
        total_cents: 12_900,
        state: State::Created,
        history: Vec::new(),
    };
    let events = vec![
        Event::Pay {
            amount_cents: 12_000,
        },
        Event::Pay {
            amount_cents: 12_900,
        },
        Event::Deliver,
        Event::Ship {
            tracking: "1Z999AA10123456784".to_string(),
        },
        Event::Cancel {
            reason: "customer request".to_string(),
        },
        Event::Deliver,
    ];
    for event in events {
        match order.apply(event) {
            Ok(_) => println!("ok       {:?}", order.state),
            Err(e) => println!("rejected {e}"),
        }
    }
    println!("Order #{} history:", order.id);
    for line in order.history {
        println!("  {line}");
    }
}
