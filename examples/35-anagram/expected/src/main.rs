// Written by hand: the Rust that the compiler must emit for main.race.

//! Anagrams: a Python function (original.py) rewritten line for line, with letters counted in a fixed array of 26,
//! the bytes of two texts walked together with `zip`, conversions with `as`, and `all`.

/// Whether `t` is an anagram of `s`: the same letters, as many times each. Both hold lowercase ASCII letters, `a` to
/// `z`. Another byte that is counted stops the program: below `a`, the `u8` would be negative; above `z`, the counts
/// end. Texts of two lengths are not counted.
fn is_anagram(s: &str, t: &str) -> bool {
    if s.chars().count() != t.chars().count() {
        return false;
    }

    let mut count: [i64; 26] = [0; 26];
    for (a, b) in s.bytes().zip(t.bytes()) {
        count[(a - 'a' as u8) as usize] += 1;
        count[(b - 'a' as u8) as usize] -= 1;
    }

    count.iter().all(|&x| x == 0)
}

fn main() {
    for (s, t) in [("anagram", "nagaram"), ("rat", "car")] {
        println!("{s} / {t}: {}", is_anagram(s, t));
    }
}
