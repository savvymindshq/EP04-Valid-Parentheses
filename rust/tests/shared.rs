#[path = "../support/mod.rs"]
mod support;

use support::json::Json;
use support::rng::Rng;
use valid_parentheses::{delete_pairs, match_with_stack};

const SIX: &[u8; 6] = b"()[]{}";

fn check(expected: bool, s: &str) {
    assert_eq!(delete_pairs(s), expected, "delete_pairs, {} characters", s.len());
    assert_eq!(match_with_stack(s), expected, "stack, {} characters", s.len());
}

#[test]
fn shared_cases() {
    // `cargo test` runs from the rust/ folder; the shared cases are one level up.
    let doc = Json::parse_file("../cases/cases.json");
    let cases = doc.get("cases").as_arr();
    assert!(!cases.is_empty());
    for c in cases {
        println!("{}", c.get("name").as_str());
        check(c.get("expected").as_bool(), c.get("text").as_str());
    }
}

/// Every string of length 0 to 7 over the six characters: 335,923 strings, 157 of them valid.
#[test]
fn every_string_of_length_0_to_7() {
    let (mut strings, mut valid) = (0, 0);
    for n in 0..=7usize {
        for code in 0..6usize.pow(n as u32) {
            let mut c = code;
            let mut s = String::with_capacity(n);
            for _ in 0..n {
                s.push(SIX[c % 6] as char);
                c /= 6;
            }
            let stack = match_with_stack(&s);
            assert_eq!(stack, delete_pairs(&s), "{s}");
            valid += stack as usize;
            strings += 1;
        }
    }
    assert_eq!((strings, valid), (335_923, 157));
}

#[test]
fn ten_thousand_levels_deep() {
    let (open, close) = ("(".repeat(10_000), ")".repeat(10_000));
    check(true, &format!("{open}{close}"));
    check(false, &format!("{open}{}", &close[1..]));
    check(false, &format!("{open}{close})"));
    check(false, &format!("{open}]{}", &close[1..]));
}

#[test]
fn random_strings_agree() {
    let mut rng = Rng::new(20261223);
    for _ in 0..100_000 {
        let s: String = (0..rng.below(41)).map(|_| SIX[rng.below(6) as usize] as char).collect();
        assert_eq!(delete_pairs(&s), match_with_stack(&s), "{s}");
    }
}

/// Open or close at random until every pair is placed.
fn random_valid(rng: &mut Rng, pairs: u64) -> Vec<u8> {
    let (mut text, mut closers, mut left) = (Vec::new(), Vec::new(), pairs);
    while left > 0 || !closers.is_empty() {
        if closers.is_empty() || (left > 0 && rng.below(2) == 0) {
            let kind = 2 * rng.below(3) as usize;
            text.push(SIX[kind]);
            closers.push(SIX[kind + 1]);
            left -= 1;
        } else {
            text.push(closers.pop().unwrap());
        }
    }
    text
}

#[test]
fn random_valid_string_breaks_when_one_character_changes() {
    let mut rng = Rng::new(20261224);
    for _ in 0..10_000 {
        let pairs = 1 + rng.below(100);
        let mut text = random_valid(&mut rng, pairs);
        check(true, std::str::from_utf8(&text).unwrap());
        let at = rng.below(text.len() as u64) as usize;
        let old = SIX.iter().position(|&c| c == text[at]).unwrap();
        text[at] = SIX[(old + 1 + rng.below(5) as usize) % 6];
        check(false, std::str::from_utf8(&text).unwrap());
    }
}
