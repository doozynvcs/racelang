//! The slices of a text, by the places of its characters (spec of Race, section 17, rule 47).

use std::ops::{Bound, RangeBounds};

/// `text[start:end]`, by the places of its characters: a part of the text, without a copy. A place counts from the
/// start: a negative one is out of range, as an index of a list is.
///
/// ```
/// assert_eq!(race_std::slice("été", 1..), "té");
/// ```
#[track_caller]
pub fn slice(text: &str, bounds: impl RangeBounds<i64>) -> &str {
    let start = match bounds.start_bound() {
        Bound::Included(&index) => offset(text, index),
        _ => 0,
    };
    let end = match bounds.end_bound() {
        Bound::Excluded(&index) => offset(text, index),
        // The end of its last character, read from the text: `index + 1` would overflow.
        Bound::Included(&index) => {
            let last = offset(text, index);
            match text[last..].chars().next() {
                Some(character) => last + character.len_utf8(),
                None => out_of_range(index, text.chars().count()),
            }
        }
        Bound::Unbounded => text.len(),
    };
    match text.get(start..end) {
        Some(part) => part,
        None => panic!("the slice ends before it starts"),
    }
}

/// Where a bound is in the UTF-8 of a text.
#[track_caller]
fn offset(text: &str, index: i64) -> usize {
    let mut rest = text.chars();
    // A negative index becomes a very large place, so it is out of range without a test of its sign.
    let place = index as usize;
    if place > 0 && rest.nth(place - 1).is_none() {
        out_of_range(index, text.chars().count());
    }
    text.len() - rest.as_str().len()
}

#[cold]
#[inline(never)]
#[track_caller]
fn out_of_range(index: i64, length: usize) -> ! {
    panic!("index {index} is out of range: the length is {length}")
}
