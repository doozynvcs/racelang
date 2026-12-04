// Written by hand: the Rust that the compiler must emit for main.race.

//! Invoicing: a class that owns its lines, structs with properties and default fields, money as
//! integer cents, enums and `match`.

#[derive(Debug, Clone, Copy, PartialEq)]
enum Category {
    Goods,
    Service,
    Shipping,
}

#[derive(Debug, Clone, PartialEq)]
struct LineItem {
    description: String,
    category: Category,
    unit_price_cents: i64,
    quantity: i64,
}

impl LineItem {
    fn total_cents(&self) -> i64 {
        self.unit_price_cents * self.quantity
    }

    fn vat_percent(&self) -> i64 {
        match self.category {
            Category::Goods | Category::Service => 20,
            Category::Shipping => 0,
        }
    }
}

#[derive(Debug, Clone)]
struct Invoice {
    number: String,
    customer: String,
    items: Vec<LineItem>,
}

impl Invoice {
    fn add(&mut self, item: LineItem) {
        self.items.push(item);
    }

    fn subtotal_cents(&self) -> i64 {
        self.items.iter().map(|item| item.total_cents()).sum()
    }

    fn vat_cents(&self) -> i64 {
        self.items
            .iter()
            .map(|item| (item.total_cents() * item.vat_percent() + 50) / 100)
            .sum()
    }
}

fn money(cents: i64) -> String {
    format!("{}.{:02}", cents / 100, cents % 100)
}

fn main() {
    let mut invoice = Invoice {
        number: "INV-2026-0042".to_string(),
        customer: "Acme Robotics".to_string(),
        items: Vec::new(),
    };
    invoice.add(LineItem {
        description: "Servo motor".to_string(),
        category: Category::Goods,
        unit_price_cents: 4_990,
        quantity: 12,
    });
    invoice.add(LineItem {
        description: "Installation".to_string(),
        category: Category::Service,
        unit_price_cents: 35_000,
        quantity: 1,
    });
    invoice.add(LineItem {
        description: "Express shipping".to_string(),
        category: Category::Shipping,
        unit_price_cents: 2_500,
        quantity: 1,
    });

    println!("Invoice {} for {}", invoice.number, invoice.customer);
    for item in &invoice.items {
        let unit = money(item.unit_price_cents);
        let total = money(item.total_cents());
        println!(
            "  {:<18} {:>3} x {unit:>8} = {total:>9}",
            item.description, item.quantity
        );
    }
    let subtotal = invoice.subtotal_cents();
    let vat = invoice.vat_cents();
    println!("  Subtotal {:>36}", money(subtotal));
    println!("  VAT      {:>36}", money(vat));
    println!("  Total    {:>36}", money(subtotal + vat));
}
