// Written by hand: the Rust that the compiler must emit for main.race.

//! Product catalog and stock management for the shop.
//!
//! Create an [Inventory], register products with [Inventory::add], then sell them with
//! [Inventory::take]. Stock errors are reported as [StockError].
//!
//! Every example in this module starts from the same shop: 3 keyboards at 49.90 and a mouse with
//! no stock left, for a total value of 149.70.
//!
//! # Examples
//!
//! Setup, run before every example of this module:
//!
//! ```
//! # use inventory::*;
//! # use rust_decimal_macros::dec;
//! let mut shop = Inventory::default();
//! shop.add(Product {
//!     name: "Keyboard".to_string(),
//!     price: dec!(49.90),
//!     stock: 3,
//! });
//! shop.add(Product {
//!     name: "Mouse".to_string(),
//!     price: dec!(19.90),
//!     stock: 0,
//! });
//! # Ok::<(), Box<dyn std::error::Error>>(())
//! ```
//!
//! Quick tour:
//!
//! ```
//! # use inventory::*;
//! # use rust_decimal_macros::dec;
//! # let mut shop = Inventory::default();
//! # shop.add(Product { name: "Keyboard".to_string(), price: dec!(49.90), stock: 3 });
//! # shop.add(Product { name: "Mouse".to_string(), price: dec!(19.90), stock: 0 });
//! # let mut __out = String::new();
//! # macro_rules! println { ($($t:tt)*) => {{ use std::fmt::Write as _; writeln!(__out, $($t)*).unwrap(); }} }
//! assert!(shop.total_value() == dec!(149.70));
//! shop.take("Keyboard", 1)?;
//! println!("Stock value: {:.2}", shop.total_value());
//! # assert_eq!(__out, "Stock value: 99.80\n");
//! # Ok::<(), Box<dyn std::error::Error>>(())
//! ```
//!
//! Output:
//!
//! ```text
//! Stock value: 99.80
//! ```
//!
//! Structure of a shop program (not run: sketch: `...` stands for your own code):
//!
//! ```race
//! shop is Inventory()
//! // ... register your products with shop.add(...) ...
//! match shop.take(name, quantity)
//!     ok product => ...
//!     err e => ...
//! ```

use race_std::{Error, ErrorClass, Failure};
use rust_decimal::Decimal;
use rust_decimal_macros::dec;
use std::collections::HashMap;
use std::fmt;

/// A product sold in the shop.
///
/// # Examples
///
/// Creating a product:
///
/// ```
/// # use inventory::*;
/// # use rust_decimal_macros::dec;
/// # let mut shop = Inventory::default();
/// # shop.add(Product { name: "Keyboard".to_string(), price: dec!(49.90), stock: 3 });
/// # shop.add(Product { name: "Mouse".to_string(), price: dec!(19.90), stock: 0 });
/// # let mut __out = String::new();
/// # macro_rules! println { ($($t:tt)*) => {{ use std::fmt::Write as _; writeln!(__out, $($t)*).unwrap(); }} }
/// let keyboard = Product {
///     name: "Keyboard".to_string(),
///     price: dec!(49.90),
///     stock: 3,
/// };
/// // The stock defaults to 0.
/// let mouse = Product {
///     name: "Mouse".to_string(),
///     price: dec!(19.90),
///     stock: 0,
/// };
/// println!("{}: {} in stock", keyboard.name, keyboard.stock);
/// println!("{}: {} in stock", mouse.name, mouse.stock);
/// # assert_eq!(__out, "Keyboard: 3 in stock\nMouse: 0 in stock\n");
/// # Ok::<(), Box<dyn std::error::Error>>(())
/// ```
///
/// Output:
///
/// ```text
/// Keyboard: 3 in stock
/// Mouse: 0 in stock
/// ```
#[derive(Debug, Clone, PartialEq)]
pub struct Product {
    /// Display name. Also the key used by [Inventory]: adding a product with the same name
    /// replaces the previous one.
    pub name: String,
    /// Unit price.
    pub price: Decimal,
    /// Number of units available.
    pub stock: i64,
}

impl Product {
    /// True when at least one unit is available.
    ///
    /// See also [Product::stock].
    pub fn is_available(&self) -> bool {
        self.stock > 0
    }
}

/// Errors that can occur while managing stock.
///
/// Returned by [Inventory::take].
pub struct StockError {
    #[doc(hidden)]
    pub base: Error,
}

impl fmt::Display for StockError {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        f.write_str(self.message_or("StockError"))
    }
}

race_std::error_class!(StockError);

/// No product with this name is registered.
pub struct NotFound {
    #[doc(hidden)]
    pub base: StockError,
    /// The name that was looked up.
    pub name: String,
}

impl fmt::Display for NotFound {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        write!(f, "no product is named {}", self.name)
    }
}

race_std::error_class!(NotFound);

/// The product exists, but not enough units are in stock.
pub struct OutOfStock {
    #[doc(hidden)]
    pub base: StockError,
    /// The product name.
    pub name: String,
    /// The quantity that was asked for.
    pub requested: i64,
}

impl fmt::Display for OutOfStock {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        write!(f, "not enough {}: {} requested", self.name, self.requested)
    }
}

race_std::error_class!(OutOfStock);

/// Stores products and manages their stock levels.
///
/// Products are indexed by [Product::name]. An inventory is a class: it has one owner at a time.
///
/// # Examples
///
/// Wrong: Using an inventory after giving it away (does not compile: `use-after-move`):
///
/// ```compile_fail,E0382
/// # use inventory::*;
/// # use rust_decimal_macros::dec;
/// # let mut shop = Inventory::default();
/// # shop.add(Product { name: "Keyboard".to_string(), price: dec!(49.90), stock: 3 });
/// # shop.add(Product { name: "Mouse".to_string(), price: dec!(19.90), stock: 0 });
/// let backup = shop;
/// println!("{}", shop.total_value()); // `shop` now belongs to `backup`
/// # Ok::<(), Box<dyn std::error::Error>>(())
/// ```
///
/// Right: Copying it instead:
///
/// ```
/// # use inventory::*;
/// # use rust_decimal_macros::dec;
/// # let mut shop = Inventory::default();
/// # shop.add(Product { name: "Keyboard".to_string(), price: dec!(49.90), stock: 3 });
/// # shop.add(Product { name: "Mouse".to_string(), price: dec!(19.90), stock: 0 });
/// # let mut __out = String::new();
/// # macro_rules! println { ($($t:tt)*) => {{ use std::fmt::Write as _; writeln!(__out, $($t)*).unwrap(); }} }
/// let backup = shop.clone();
/// println!("{}", shop.total_value());
/// # assert_eq!(__out, "149.70\n");
/// # Ok::<(), Box<dyn std::error::Error>>(())
/// ```
///
/// Output:
///
/// ```text
/// 149.70
/// ```
#[derive(Debug, Clone, Default)]
pub struct Inventory {
    items: HashMap<String, Product>,
}

impl Inventory {
    /// Adds a product to the inventory. A product with the same [Product::name] is replaced.
    ///
    /// # Parameters
    ///
    /// - `product`: The product to register.
    ///
    /// # Examples
    ///
    /// Replacing an existing product:
    ///
    /// ```
    /// # use inventory::*;
    /// # use rust_decimal_macros::dec;
    /// # let mut shop = Inventory::default();
    /// # shop.add(Product { name: "Keyboard".to_string(), price: dec!(49.90), stock: 3 });
    /// # shop.add(Product { name: "Mouse".to_string(), price: dec!(19.90), stock: 0 });
    /// shop.add(Product {
    ///     name: "Keyboard".to_string(),
    ///     price: dec!(39.90),
    ///     stock: 3,
    /// });
    /// assert!(shop.total_value() == dec!(119.70));
    /// # Ok::<(), Box<dyn std::error::Error>>(())
    /// ```
    pub fn add(&mut self, product: Product) {
        self.items.insert(product.name.clone(), product);
    }

    /// Removes `quantity` units of a product from stock.
    ///
    /// # Parameters
    ///
    /// - `name`: Name of the product, as given by [Product::name].
    /// - `quantity`: Number of units to remove.
    ///
    /// # Returns
    ///
    /// A copy of the updated product. Modifying it does not affect the inventory.
    ///
    /// # Errors
    ///
    /// - [NotFound]: If no product is named `name`.
    /// - [OutOfStock]: If fewer than `quantity` units are in stock. The stock is left unchanged.
    ///
    /// # Examples
    ///
    /// Selling some units:
    ///
    /// ```
    /// # use inventory::*;
    /// # use rust_decimal_macros::dec;
    /// # let mut shop = Inventory::default();
    /// # shop.add(Product { name: "Keyboard".to_string(), price: dec!(49.90), stock: 3 });
    /// # shop.add(Product { name: "Mouse".to_string(), price: dec!(19.90), stock: 0 });
    /// # let mut __out = String::new();
    /// # macro_rules! println { ($($t:tt)*) => {{ use std::fmt::Write as _; writeln!(__out, $($t)*).unwrap(); }} }
    /// let sold = shop.take("Keyboard", 2)?;
    /// println!("Sold {}, {} left", sold.name, sold.stock);
    /// # assert_eq!(__out, "Sold Keyboard, 1 left\n");
    /// # Ok::<(), Box<dyn std::error::Error>>(())
    /// ```
    ///
    /// Output:
    ///
    /// ```text
    /// Sold Keyboard, 1 left
    /// ```
    ///
    /// The returned product is a copy:
    ///
    /// ```
    /// # use inventory::*;
    /// # use rust_decimal_macros::dec;
    /// # let mut shop = Inventory::default();
    /// # shop.add(Product { name: "Keyboard".to_string(), price: dec!(49.90), stock: 3 });
    /// # shop.add(Product { name: "Mouse".to_string(), price: dec!(19.90), stock: 0 });
    /// let mut copy = shop.take("Keyboard", 1)?;
    /// copy.stock = 100; // only changes the copy
    /// assert!(shop.total_value() == dec!(99.80));
    /// # Ok::<(), Box<dyn std::error::Error>>(())
    /// ```
    ///
    /// Asking for more than available (fails with [OutOfStock]):
    ///
    /// ```
    /// # use inventory::*;
    /// # use rust_decimal_macros::dec;
    /// # let mut shop = Inventory::default();
    /// # shop.add(Product { name: "Keyboard".to_string(), price: dec!(49.90), stock: 3 });
    /// # shop.add(Product { name: "Mouse".to_string(), price: dec!(19.90), stock: 0 });
    /// # let result = (|| -> Result<(), race_std::Failure> {
    /// shop.take("Keyboard", 5)?;
    /// # Ok(())
    /// # })();
    /// # assert!(result.is_err_and(|error| error.is::<OutOfStock>()));
    /// # Ok::<(), Box<dyn std::error::Error>>(())
    /// ```
    ///
    /// Saving the stock value after a sale (not run):
    ///
    /// ```no_run
    /// # use inventory::*;
    /// # use rust_decimal_macros::dec;
    /// # let mut shop = Inventory::default();
    /// # shop.add(Product { name: "Keyboard".to_string(), price: dec!(49.90), stock: 3 });
    /// # shop.add(Product { name: "Mouse".to_string(), price: dec!(19.90), stock: 0 });
    /// use std::fs;
    ///
    /// shop.take("Keyboard", 1)?;
    /// fs::write("stock.txt", format!("{:.2}", shop.total_value()))?;
    /// # Ok::<(), Box<dyn std::error::Error>>(())
    /// ```
    pub fn take(&mut self, name: &str, quantity: i64) -> Result<Product, Failure> {
        let Some(product) = self.items.get(name) else {
            return Err(Failure::from(NotFound {
                base: StockError {
                    base: Error::new(String::new(), None),
                },
                name: name.to_string(),
            })
            .at("Inventory.take (main.race:160)"));
        };
        if product.stock < quantity {
            return Err(Failure::from(OutOfStock {
                base: StockError {
                    base: Error::new(String::new(), None),
                },
                name: name.to_string(),
                requested: quantity,
            })
            .at("Inventory.take (main.race:162)"));
        }
        self.items.get_mut(name).unwrap().stock -= quantity;
        Ok(self.items[name].clone())
    }

    /// Total value of all products in stock: the sum of [Product::price] × [Product::stock].
    ///
    /// # Returns
    ///
    /// The total value, `0` for an empty inventory.
    ///
    /// # Examples
    ///
    /// Large inventories stay fast:
    ///
    /// ```
    /// # use inventory::*;
    /// # use rust_decimal_macros::dec;
    /// # let mut shop = Inventory::default();
    /// # shop.add(Product { name: "Keyboard".to_string(), price: dec!(49.90), stock: 3 });
    /// # shop.add(Product { name: "Mouse".to_string(), price: dec!(19.90), stock: 0 });
    /// # let __start = std::time::Instant::now();
    /// for i in 0_i64..10_000 {
    ///     shop.add(Product {
    ///         name: format!("Item {i}"),
    ///         price: dec!(1.00),
    ///         stock: 1,
    ///     });
    /// }
    /// assert!(shop.total_value() == dec!(10_149.70));
    /// # assert!(__start.elapsed() <= std::time::Duration::from_secs(1), "the example took longer than 1s");
    /// # Ok::<(), Box<dyn std::error::Error>>(())
    /// ```
    pub fn total_value(&self) -> Decimal {
        self.items
            .values()
            .map(|p| p.price * Decimal::from(p.stock))
            .sum()
    }
}

#[doc(hidden)]
pub fn __race_main() {
    let mut shop = Inventory {
        items: HashMap::new(),
    };
    shop.add(Product {
        name: "Keyboard".to_string(),
        price: dec!(49.90),
        stock: 3,
    });
    shop.add(Product {
        name: "Mouse".to_string(),
        price: dec!(19.90),
        stock: 0,
    });

    let orders = vec![
        ("Keyboard", 2),
        ("Keyboard", 5),
        ("Mouse", 1),
        ("Monitor", 1),
    ];
    for (name, quantity) in orders {
        match shop.take(name, quantity) {
            Ok(p) => println!(
                "Sold {quantity} {}, {} left, available: {}",
                p.name,
                p.stock,
                p.is_available()
            ),
            Err(e) if e.is::<OutOfStock>() => println!(
                "Not enough {} (asked {})",
                e.get::<OutOfStock>().name,
                e.get::<OutOfStock>().requested
            ),
            Err(e) if e.is::<NotFound>() => {
                println!("Unknown product: {}", e.get::<NotFound>().name)
            }
            Err(e) => println!("{e}"),
        }
    }

    println!("Stock value: {:.2}", shop.total_value());
}
