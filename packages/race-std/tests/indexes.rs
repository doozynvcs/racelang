//! Indexes and bounds that count from the end, and the characters of a text: every place of small lists and texts,
//! against what their meaning says.

use race_std::{bound, char_at, character, item, item_mut, position, slice};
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

/// Where an index leads in something of `length` elements.
fn place(index: i64, length: usize) -> Option<usize> {
    let place = index as i128 + if index < 0 { length as i128 } else { 0 };
    (0..length as i128)
        .contains(&place)
        .then_some(place as usize)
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
fn an_index_reads_and_writes_from_both_ends() {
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
                    let message = format!("index {index} is out of range: the length is {length}");
                    assert_eq!(stops(|| *item(&list, index)), message);
                    assert_eq!(stops(|| *item_mut(&mut changed, index)), message);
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
fn a_position_to_remove_is_an_index() {
    for length in 0..4 {
        for index in (-6..6).chain(FAR) {
            match place(index, length) {
                Some(place) => assert_eq!(position(index, length), place),
                None => assert_eq!(
                    stops(|| position(index, length)),
                    format!("index {index} is out of range: the length is {length}")
                ),
            }
        }
    }
}

/// Only a list of elements without size can be as long as an `int` counts: no index far below its start may wrap around
/// to a valid place.
#[test]
fn the_longest_list_has_no_wrong_place() {
    let length = i64::MAX as usize;
    let mut list = vec![(); length];
    for index in [0, 1, i64::MAX - 1, -1, -i64::MAX] {
        assert_eq!(Some(position(index, length)), place(index, length));
        *item_mut(&mut list, index) = *item(&list, index);
    }
    for index in [i64::MAX, i64::MIN] {
        assert_eq!(place(index, length), None);
        let message = format!("index {index} is out of range: the length is {length}");
        assert_eq!(stops(|| position(index, length)), message);
        assert_eq!(stops(|| *item(&list, index)), message);
        assert_eq!(stops(|| *item_mut(&mut list, index)), message);
    }
    assert_eq!(bound(i64::MAX, length), length);
    assert_eq!(bound(-i64::MAX, length), 0);
    assert_eq!(
        stops(|| bound(i64::MIN, length)),
        format!("index {} is out of range: the length is {length}", i64::MIN)
    );
}

#[test]
fn a_bound_may_be_the_length() {
    for length in 0..4 {
        for index in (-6..6).chain(FAR) {
            let end = (index == length as i64).then_some(length);
            match place(index, length).or(end) {
                Some(place) => assert_eq!(bound(index, length), place),
                None => assert_eq!(
                    stops(|| bound(index, length)),
                    format!("index {index} is out of range: the length is {length}")
                ),
            }
        }
    }
}

#[test]
fn an_element_is_lent() {
    let mut pets = [String::from("Rex"), String::from("Tom")];
    item_mut(&mut pets, -1).push('!');
    let last: &String = item(&pets, -1);
    assert_eq!(last, "Tom!");
    let mut grid = vec![vec![1, 2], vec![3, 4]];
    *item_mut(item_mut(&mut grid, -2), -1) += 10;
    assert_eq!(*item(item(&grid, 0), 1), 12);
}

#[test]
fn text_counts_in_characters() {
    for text in ["", "a", "été", "aé€😀", "e\u{301}"] {
        let letters: Vec<char> = text.chars().collect();
        for index in (-6..6).chain(FAR) {
            let expected = place(index, letters.len()).map(|place| letters[place]);
            assert_eq!(char_at(text, index), expected);
            match expected {
                Some(letter) => assert_eq!(character(text, index), letter),
                None => assert_eq!(
                    stops(|| character(text, index)),
                    format!(
                        "index {index} is out of range: the length is {}",
                        letters.len()
                    )
                ),
            }
        }
    }
}

#[test]
fn a_slice_of_text_is_the_slice_of_its_characters() {
    for text in ["", "a", "été", "aé€😀"] {
        let letters: Vec<char> = text.chars().collect();
        let length = letters.len();
        let model = |index| place(index, length).or((index == length as i64).then_some(length));
        for start in (-6..6).chain(FAR) {
            let Some(first) = model(start) else {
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
                match model(end) {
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
            match place(end, length) {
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
    assert_eq!(slice("été", 1..=0), "");
    assert_eq!(
        stops_with(|| slice("été", 2..=0)),
        "the slice ends before it starts"
    );
}

#[test]
fn a_slice_of_text_is_lent() {
    let text = String::from("été");
    let part = slice(&text, 1..);
    assert!(std::ptr::eq(part, &text[2..]));
}
