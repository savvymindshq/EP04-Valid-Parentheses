//! Times both approaches on the shared inputs.
//!   cargo build --release && target/release/bench <inputs-dir> <out.json>
#[path = "../../support/mod.rs"]
mod support;

use std::hint::black_box;
use support::harness;

type Approach = fn(&str) -> bool;

fn main() {
    let args: Vec<String> = std::env::args().collect();
    let (dir, out) = (&args[1], &args[2]);
    let m = harness::read_manifest(dir);
    let approaches: [(&str, Approach); 2] =
        [("deletePairs", valid_parentheses::delete_pairs), ("stack", valid_parentheses::match_with_stack)];
    let mut rows = Vec::new();
    for (approach, f) in approaches {
        for name in m.inputs_for(approach) {
            let input = harness::load_input(dir, &m, name);
            let (text, shape) = (input.get("text").as_str(), input.get("shape").as_str());
            let n = input.get("n").as_i64() as usize;
            let expected = input.get("expected").as_bool();
            let call = || f(black_box(text)) as i64;
            assert_eq!(text.len(), n);
            assert_eq!(call(), expected as i64, "wrong answer on {name}");
            let r = harness::measure(approach, shape, n, call, &m.protocol);
            println!("rust     {approach:<11} {shape:<6} n={n:>7} median={:>14} ns runs={}", r.median_ns, r.runs);
            rows.push(r);
        }
    }
    harness::write_results(out, &rows);
}
