//! The indexes of a list, which never count from the end at run time, and the slices of a text, by the places of its
//! characters: every place of small lists and texts, against what their meaning says.

use race_std::Place::{self, End, Start};
use race_std::{from_end, item, item_mut, slice, slice_end};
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

/// What the program says for an index out of range.
fn out_of_range(index: i64, length: usize) -> String {
    format!("index {index} is out of range: the length is {length}")
}

/// Where an index leads in something of `length` elements: a place from the start. A negative index leads nowhere: it
/// never counts from the end.
fn place(index: i64, length: usize) -> Option<usize> {
    usize::try_from(index).ok().filter(|&place| place < length)
}

/// Where a bound of a slice leads: a place from the start, up to the length itself.
fn bound(index: i64, length: usize) -> Option<usize> {
    usize::try_from(index).ok().filter(|&place| place <= length)
}

/// Where a bound of `slice_end` leads, and the index that the program wrote for it.
fn bound_of(place: Place, length: usize) -> (Option<usize>, i64) {
    match place {
        Start(index) => (bound(index, length), index),
        End(k) => (length.checked_sub(k), -(k as i64)),
    }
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
fn an_index_reads_and_writes_from_the_start_only() {
    for length in 0..4 {
        let list: Vec<usize> = (0..length).collect();
        for index in (-6..6).chain(FAR) {
            let mut changed = list.clone();
            match place(index, length) {
                Some(place) => {
                    assert_eq!(*item(&list, index), place);
                    *item_mut(&mut changed, index) = 9;
                    assert_eq!(changed[place], 9);
                }
                None => {
                    assert_eq!(stops(|| *item(&list, index)), out_of_range(index, length));
                    assert_eq!(
                        stops(|| *item_mut(&mut changed, index)),
                        out_of_range(index, length)
                    );
                    assert_eq!(changed, list);
                }
            }
        }
    }
}

/// The list is the middle of a larger one, so that an index which leaves it would be seen: it would change a 7, or
/// give another place than the one expected.
#[test]
fn no_index_leaves_its_list() {
    for length in 0..4 {
        let around = [7; 12];
        let list = 4..4 + length;
        let near = -(length as i64) - 1..=length as i64 + 1;
        for index in near.chain([i64::MIN, i64::MAX]) {
            let mut changed = around;
            let expected = place(index, length).map(|place| 4 + place);
            let read = catch_unwind(|| std::ptr::from_ref(item(&around[list.clone()], index)));
            let wrote = catch_unwind(AssertUnwindSafe(|| {
                *item_mut(&mut changed[list.clone()], index) = 1;
            }));
            match expected {
                Some(place) => {
                    assert!(std::ptr::eq(read.unwrap(), &around[place]));
                    let mut model = around;
                    model[place] = 1;
                    assert!(wrote.is_ok());
                    assert_eq!(changed, model);
                }
                None => {
                    assert!(read.is_err() && wrote.is_err());
                    assert_eq!(changed, around);
                }
            }
        }
    }
}

#[test]
fn a_negative_literal_counts_from_the_end() {
    for length in 0..4 {
        for k in (1..6).chain([i64::MAX as usize]) {
            let place = length as i128 - k as i128;
            if place >= 0 {
                assert_eq!(from_end(length, k) as i128, place);
            } else {
                assert_eq!(
                    stops(|| from_end(length, k)),
                    out_of_range(-(k as i64), length)
                );
            }
        }
    }
}

/// Only a list of elements without size can be as long as an `int` counts: no index far below its start may wrap
/// around to a valid place.
#[test]
fn the_longest_list_has_no_wrong_place() {
    let length = i64::MAX as usize;
    let mut list = vec![(); length];
    for index in [0, 1, i64::MAX - 1] {
        *item_mut(&mut list, index) = *item(&list, index);
    }
    for index in [i64::MAX, -1, -i64::MAX, i64::MIN] {
        assert_eq!(stops(|| *item(&list, index)), out_of_range(index, length));
        assert_eq!(
            stops(|| *item_mut(&mut list, index)),
            out_of_range(index, length)
        );
    }
    assert_eq!(from_end(length, 1), length - 1);
    assert_eq!(from_end(length, length), 0);
}

#[test]
fn an_element_is_lent() {
    let mut pets = [String::from("Rex"), String::from("Tom")];
    item_mut(&mut pets, 1).push('!');
    let last: &String = item(&pets, 1);
    assert_eq!(last, "Tom!");
    let mut grid = vec![vec![1, 2], vec![3, 4]];
    *item_mut(item_mut(&mut grid, 0), 1) += 10;
    assert_eq!(*item(item(&grid, 0), 1), 12);
}

#[test]
fn a_slice_of_text_is_the_slice_of_its_characters() {
    for text in ["", "a", "été", "aé€😀"] {
        let letters: Vec<char> = text.chars().collect();
        let length = letters.len();
        for start in (-6..6).chain(FAR) {
            let Some(first) = bound(start, length) else {
                assert_eq!(stops(|| slice(text, start..)), out_of_range(start, length));
                assert_eq!(stops(|| slice(text, ..start)), out_of_range(start, length));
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
                match bound(end, length) {
                    Some(last) if first <= last => assert_eq!(
                        slice(text, start..end),
                        letters[first..last].iter().collect::<String>()
                    ),
                    Some(_) => assert_eq!(
                        stops_with(|| slice(text, start..end)),
                        "the slice ends before it starts"
                    ),
                    None => {
                        assert_eq!(stops(|| slice(text, start..end)), out_of_range(end, length))
                    }
                }
            }
        }
        assert_eq!(slice(text, ..), text);
    }
}

/// `slice_end` takes bounds from the start and bounds written as negative literals, in every pair.
#[test]
fn a_negative_literal_slices_a_text_from_its_end() {
    let places: Vec<Place> = (-2..6).map(Start).chain((1..6).map(End)).collect();
    for text in ["", "a", "été", "aé€😀"] {
        let letters: Vec<char> = text.chars().collect();
        let length = letters.len();
        let part = |first: usize, last: usize| letters[first..last].iter().collect::<String>();
        for &start in &places {
            let (first, start_index) = bound_of(start, length);
            match first {
                Some(first) => {
                    assert_eq!(slice_end(text, start..), part(first, length));
                    assert_eq!(slice_end(text, ..start), part(0, first));
                }
                None => {
                    assert_eq!(
                        stops(|| slice_end(text, start..)),
                        out_of_range(start_index, length)
                    );
                    assert_eq!(
                        stops(|| slice_end(text, ..start)),
                        out_of_range(start_index, length)
                    );
                }
            }
            for &end in &places {
                let (last, end_index) = bound_of(end, length);
                match (first, last) {
                    (None, _) => assert_eq!(
                        stops(|| slice_end(text, start..end)),
                        out_of_range(start_index, length)
                    ),
                    (Some(_), None) => assert_eq!(
                        stops(|| slice_end(text, start..end)),
                        out_of_range(end_index, length)
                    ),
                    (Some(first), Some(last)) if first <= last => {
                        assert_eq!(slice_end(text, start..end), part(first, last));
                    }
                    (Some(_), Some(_)) => assert_eq!(
                        stops_with(|| slice_end(text, start..end)),
                        "the slice ends before it starts"
                    ),
                }
            }
        }
        assert_eq!(slice_end(text, ..), text);
    }
}

/// The last character of `start..=end` is part of the slice, so `end` is the place of one.
#[test]
fn a_slice_of_text_may_include_its_end() {
    for text in ["", "a", "été", "aé€😀"] {
        let letters: Vec<char> = text.chars().collect();
        let length = letters.len();
        for end in (-6..6).chain(FAR) {
            match place(end, length) {
                Some(last) => assert_eq!(
                    slice(text, ..=end),
                    letters[..=last].iter().collect::<String>()
                ),
                None => assert_eq!(stops(|| slice(text, ..=end)), out_of_range(end, length)),
            }
        }
    }
    assert_eq!(slice("été", 1..=1), "t");
    assert_eq!(slice_end("été", ..=End(1)), "été");
    assert_eq!(slice_end("été", ..=End(3)), "é");
    assert_eq!(stops(|| slice_end("", ..=End(1))), out_of_range(-1, 0));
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
    assert!(std::ptr::eq(slice(&text, 1..), &text[2..]));
    assert!(std::ptr::eq(slice_end(&text, End(2)..), &text[2..]));
}
