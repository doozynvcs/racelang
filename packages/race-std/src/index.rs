//! Indexes and bounds that count from the end when they are negative, and the characters of a text (spec of Race,
//! section 17, rules 12, 17 and 47).

use std::hint::{assert_unchecked, cold_path};
use std::ops::{Bound, RangeBounds};

/// The position of an index. An index that is not negative costs the test that Rust makes: only its failure looks
/// further.
#[inline]
#[track_caller]
fn position(index: i64, length: usize) -> usize {
    let mut position = index as usize;
    if position >= length {
        cold_path();
        // From the end for a negative index, and out of range again for any other.
        position = position.wrapping_add(length);
        if position >= length {
            out_of_range(index, length);
        }
    }
    // SAFETY: `position < length` holds here. Either the first `if` was false, which says so. Or it was true, and the
    // second `if` tested the new `position`: false says so again, and true called `out_of_range`, which never returns
    // (`-> !`). Nothing changes `position` or `length` after that.
    // Without this promise, the optimizer tests the position again in the caller (decision 0068 has the numbers).
    #[allow(unsafe_code)]
    unsafe {
        assert_unchecked(position < length)
    };
    position
}

/// `list[index]`: from the end for a negative index.
///
/// ```
/// assert_eq!(*race_std::item(&[1, 2, 3], -1), 3);
/// ```
#[inline]
#[track_caller]
pub fn item<T>(list: &[T], index: i64) -> &T {
    &list[position(index, list.len())]
}

/// `list[index]`, to change the element.
#[inline]
#[track_caller]
pub fn item_mut<T>(list: &mut [T], index: i64) -> &mut T {
    let position = position(index, list.len());
    &mut list[position]
}

/// The position of a bound of a slice, which may be the length itself.
///
/// ```
/// let list = [1, 2, 3];
/// assert_eq!(list[race_std::bound(-2, list.len())..], [2, 3]);
/// ```
#[inline]
#[track_caller]
pub fn bound(index: i64, length: usize) -> usize {
    let position = index as usize;
    if position <= length {
        return position;
    }
    cold_path();
    let position = position.wrapping_add(length);
    if position >= length {
        out_of_range(index, length);
    }
    position
}

/// `text[index]`: the character at that place, from the end for a negative index. It walks the text.
#[track_caller]
pub fn character(text: &str, index: i64) -> char {
    match char_at(text, index) {
        Some(character) => character,
        None => out_of_range(index, text.chars().count()),
    }
}

/// `text.char_at(index)`: the same character, or `None` out of range.
pub fn char_at(text: &str, index: i64) -> Option<char> {
    let place = index.unsigned_abs() as usize;
    if index < 0 {
        text.chars().nth_back(place - 1)
    } else {
        text.chars().nth(place)
    }
}

/// `text[start:end]`, by the places of its characters: a part of the text, without a copy.
///
/// ```
/// assert_eq!(race_std::slice("été", -2..), "té");
/// ```
#[track_caller]
pub fn slice(text: &str, bounds: impl RangeBounds<i64>) -> &str {
    let start = match bounds.start_bound() {
        Bound::Included(&index) => offset(text, index),
        _ => 0,
    };
    let end = match bounds.end_bound() {
        Bound::Excluded(&index) => offset(text, index),
        _ => text.len(),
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
    let place = index.unsigned_abs() as usize;
    let passed = match place {
        0 => return 0,
        _ if index < 0 => rest.nth_back(place - 1),
        _ => rest.nth(place - 1),
    };
    if passed.is_none() {
        out_of_range(index, text.chars().count());
    }
    if index < 0 {
        rest.as_str().len()
    } else {
        text.len() - rest.as_str().len()
    }
}

#[cold]
#[inline(never)]
#[track_caller]
fn out_of_range(index: i64, length: usize) -> ! {
    panic!("index {index} is out of range: the length is {length}")
}
