//! The slices of a text, by the places of its characters: every bound of small texts, against what its meaning says.

use race_std::slice;
use std::fmt::Debug;
use std::panic::{AssertUnwindSafe, catch_unwind};

/// What the program says when it stops.
fn stops<T: Debug>(run: impl FnOnce() -> T) -> String {
    let error = catch_unwind(AssertUnwindSafe(run)).expect_err("the program stops");
    *error.downcast::<String>().expect("a message")
}

/// The same for a `&'static str`.
fn stops_with<T: Debug>(run: impl FnOnce() -> T) -> &'static str {
    let error = catch_unwind(AssertUnwindSafe(run)).expect_err("the program stops");
    error.downcast_ref::<&'static str>().expect("a message")
}

/// Where a bound leads in something of `length` elements: a place from the start, up to the length itself. A
/// negative bound leads nowhere: it never counts from the end.
fn place(index: i64, length: usize) -> Option<usize> {
    usize::try_from(index).ok().filter(|&place| place <= length)
}

const FAR: [i64; 6] = [
    i64::MIN,
    i64::MIN + 1,
    -1_000,
    1_000,
    i64::MAX - 1,
    i64::MAX,
];

#[test]
fn a_slice_of_text_is_the_slice_of_its_characters() {
    for text in ["", "a", "été", "aé€😀"] {
        let letters: Vec<char> = text.chars().collect();
        let length = letters.len();
        for start in (-6..6).chain(FAR) {
            let Some(first) = place(start, length) else {
                let message = format!("index {start} is out of range: the length is {length}");
                assert_eq!(stops(|| slice(text, start..)), message);
                assert_eq!(stops(|| slice(text, ..start)), message);
                continue;
            };
            assert_eq!(
                slice(text, start..),
                letters[first..].iter().collect::<String>()
            );
            assert_eq!(
                slice(text, ..start),
                letters[..first].iter().collect::<String>()
            );
            for end in -6..6 {
                match place(end, length) {
                    Some(last) if first <= last => assert_eq!(
                        slice(text, start..end),
                        letters[first..last].iter().collect::<String>()
                    ),
                    Some(_) => assert_eq!(
                        stops_with(|| slice(text, start..end)),
                        "the slice ends before it starts"
                    ),
                    None => assert_eq!(
                        stops(|| slice(text, start..end)),
                        format!("index {end} is out of range: the length is {length}")
                    ),
                }
            }
        }
        assert_eq!(slice(text, ..), text);
    }
}

/// The last character of `start..=end` is part of the slice, so `end` is the place of one.
#[test]
fn a_slice_of_text_may_include_its_end() {
    for text in ["", "a", "été", "aé€😀"] {
        let letters: Vec<char> = text.chars().collect();
        let length = letters.len();
        for end in (-6..6).chain(FAR) {
            match place(end, length).filter(|&last| last < length) {
                Some(last) => assert_eq!(
                    slice(text, ..=end),
                    letters[..=last].iter().collect::<String>()
                ),
                None => assert_eq!(
                    stops(|| slice(text, ..=end)),
                    format!("index {end} is out of range: the length is {length}")
                ),
            }
        }
    }
    assert_eq!(slice("été", 1..=1), "t");
    // Bounds that cross on purpose, in variables: Clippy refuses a literal range that ends before it starts.
    let (zero, one, two) = (0, 1, 2);
    assert_eq!(slice("été", one..=zero), "");
    assert_eq!(
        stops_with(|| slice("été", two..=zero)),
        "the slice ends before it starts"
    );
}

#[test]
fn a_slice_of_text_is_lent() {
    let text = String::from("été");
    let part = slice(&text, 1..);
    assert!(std::ptr::eq(part, &text[2..]));
}
