// Written by hand: the Rust that the compiler must emit for main.race.

//! A limit order book with price-time priority: enums, sorted insertion, a matching loop, integer
//! prices, functions that modify their parameters.

#[derive(Debug, Clone, Copy, PartialEq)]
enum Side {
    Buy,
    Sell,
}

#[derive(Debug, Clone, Copy, PartialEq)]
struct Order {
    id: i64,
    side: Side,
    price_ticks: i64,
    quantity: i64,
}

#[derive(Debug, Clone, Copy, PartialEq)]
struct Trade {
    buy_id: i64,
    sell_id: i64,
    price_ticks: i64,
    quantity: i64,
}

/// Matches two orders; both quantities go down.
fn fill(buy: &mut Order, sell: &mut Order, price_ticks: i64) -> Trade {
    let quantity = buy.quantity.min(sell.quantity);
    buy.quantity -= quantity;
    sell.quantity -= quantity;
    Trade {
        buy_id: buy.id,
        sell_id: sell.id,
        price_ticks,
        quantity,
    }
}

#[derive(Debug, Clone)]
struct OrderBook {
    bids: Vec<Order>,
    asks: Vec<Order>,
}

impl OrderBook {
    fn submit(&mut self, order: Order) -> Vec<Trade> {
        let mut taker = order;
        let mut trades: Vec<Trade> = Vec::new();
        if taker.side == Side::Buy {
            while taker.quantity > 0
                && !self.asks.is_empty()
                && self.asks[0].price_ticks <= taker.price_ticks
            {
                let price = self.asks[0].price_ticks;
                trades.push(fill(&mut taker, &mut self.asks[0], price));
                if self.asks[0].quantity == 0 {
                    self.asks.remove(0);
                }
            }
        } else {
            while taker.quantity > 0
                && !self.bids.is_empty()
                && self.bids[0].price_ticks >= taker.price_ticks
            {
                let price = self.bids[0].price_ticks;
                trades.push(fill(&mut self.bids[0], &mut taker, price));
                if self.bids[0].quantity == 0 {
                    self.bids.remove(0);
                }
            }
        }
        if taker.quantity > 0 {
            self.rest(taker);
        }
        trades
    }

    /// Inserts after every order with the same or a better price (time priority).
    fn rest(&mut self, order: Order) {
        if order.side == Side::Buy {
            let position = self
                .bids
                .iter()
                .filter(|o| o.price_ticks >= order.price_ticks)
                .count();
            self.bids.insert(position, order);
        } else {
            let position = self
                .asks
                .iter()
                .filter(|o| o.price_ticks <= order.price_ticks)
                .count();
            self.asks.insert(position, order);
        }
    }
}

fn format_price(ticks: i64) -> String {
    format!("{}.{:02}", ticks / 100, ticks % 100)
}

fn main() {
    let mut book = OrderBook {
        bids: Vec::new(),
        asks: Vec::new(),
    };
    let orders = vec![
        Order {
            id: 1,
            side: Side::Sell,
            price_ticks: 10_150,
            quantity: 300,
        },
        Order {
            id: 2,
            side: Side::Sell,
            price_ticks: 10_125,
            quantity: 200,
        },
        Order {
            id: 3,
            side: Side::Buy,
            price_ticks: 10_075,
            quantity: 500,
        },
        Order {
            id: 4,
            side: Side::Sell,
            price_ticks: 10_125,
            quantity: 100,
        },
        Order {
            id: 5,
            side: Side::Buy,
            price_ticks: 10_140,
            quantity: 250,
        },
        Order {
            id: 6,
            side: Side::Sell,
            price_ticks: 10_050,
            quantity: 600,
        },
    ];
    for order in orders {
        for trade in book.submit(order) {
            println!(
                "trade: buyer #{} seller #{} {} @ {}",
                trade.buy_id,
                trade.sell_id,
                trade.quantity,
                format_price(trade.price_ticks)
            );
        }
    }
    for ask in &book.asks {
        println!(
            "resting ask #{}: {} @ {}",
            ask.id,
            ask.quantity,
            format_price(ask.price_ticks)
        );
    }
    println!("resting bids: {}", book.bids.len());
}
