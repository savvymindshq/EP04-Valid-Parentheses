# Valid parentheses

![ci](https://github.com/savvymindshq/EP04-Valid-Parentheses/actions/workflows/ci.yml/badge.svg)

Companion code for the Savvy Minds video [Counting Brackets Isn't Enough: Use a Stack](https://youtu.be/ThHQgyLKjis).

## The problem, in our own words

A string holds only brackets: `( ) [ ] { }`. It is valid when every opener is closed by the same kind, in the right order, and nothing is left over. `({[]}[])` is valid. `([)]` is not: the round pair closes while the square one is still open. The empty string is valid, because nothing in it is wrong.

## The principle

The opener that came last must be closed first. So keep the closers you are waiting for on a stack: an opener pushes its closer, and any closer must be the one on top. Three things can go wrong, and the code checks each: a closer when nothing is open, a closer of the wrong kind, and openers left at the end. One pass, one look at each character.

The other way is to delete every `()`, `[]` and `{}`, again and again, until nothing changes. A valid string ends up empty. It is correct, but each pass can only remove pairs that touch: 500 pairs nested inside each other need 500 passes (plus one that finds nothing), and every pass reads what is left of the string.

| Approach | Name in every language | Time | Extra space |
|---|---|---|---|
| Delete pairs until nothing changes | `deletePairs` / `DeletePairs` / `delete_pairs` | O(n²) worst case (deep nesting), O(n) when the pairs lie side by side | O(n) |
| One pass with a stack of awaited closers | `matchWithStack` / `MatchWithStack` / `match_with_stack` | O(n) | O(n) |

## Run it

Every language reads the same test cases from [`cases/cases.json`](cases/cases.json) and adds its own checks: strings nested 10,000 levels deep, random strings, random valid strings with one character changed, and every possible string up to a fixed length, with both approaches compared. C# checks every string of length 0 to 8 (2,015,539 of them); Python goes up to length 6 and the other languages up to length 7, to keep their tests quick.

| Language | Folder | Test | Benchmark |
|---|---|---|---|
| C# (.NET 10) | [`csharp/`](csharp) | `dotnet test -c Release` | `dotnet run -c Release --project bench/ValidParentheses.Bench` (BenchmarkDotNet) |
| F# (.NET 10) | [`fsharp/`](fsharp) | `dotnet test -c Release` | via `bench/run-all.sh` |
| OCaml 5.2+ (dune 3) | [`ocaml/`](ocaml) | `dune test --force` | via `bench/run-all.sh` |
| Rust (stable, edition 2021, std only) | [`rust/`](rust) | `cargo test` | via `bench/run-all.sh` (`cargo build --release`) |
| Python 3.12+ | [`python/`](python) | `uv run pytest` | via `bench/run-all.sh` |
| Go 1.24+ | [`go/`](go) | `go test ./...` | via `bench/run-all.sh` |
| TypeScript (Node 24+) | [`typescript/`](typescript) | `npm ci && npm test` | via `bench/run-all.sh` |

Run the commands from inside each folder. CI runs every language's tests on each push ([`.github/workflows/ci.yml`](.github/workflows/ci.yml)).

## Comparing languages

```sh
bench/run-all.sh            # all seven languages -> bench/results.json and bench/results.csv
PYPY=1 bench/run-all.sh     # also times the Python code on PyPy, labelled as an extra
python3 bench/fresh_run.py <out-dir>   # stricter and slower: each measurement alone in a fresh process, three rounds
```

How it stays fair:

- **Same inputs.** `bench/gen_inputs.py` writes them once: nested (`((((...))))`, the worst case for deleting pairs) and flat (`()()()...`, its best case). All are valid, so both approaches always do their full work.
- **Same algorithm.** Delete `()`, then `[]`, then `{}`, and repeat while the string got shorter; or one pass with a stack of awaited closers.
- **Optimized builds.** C# and F# in Release, OCaml with `dune build --profile release` (native code), Rust with `cargo build --release` (opt-level 3; bounds checks stay on), Go with `go build`, TypeScript compiled to JavaScript and run on Node, Python on CPython (PyPy only as a labelled extra; `fresh_run.py` uses PyPy).
- **Warm-up, then many runs.** Each measurement first warms up for at least 1 s (and at least 2 calls), so the JIT runtimes (.NET's tiered compilation, V8, PyPy) are running optimized code before timing starts. Then it times each call alone until it has at least 5 runs and 0.5 s (or 3 runs and 3 s for slow cases), and reports the median and the spread (25th and 75th percentile, min and max). Only the call is timed: no process start, file loading or JIT outside the warm-up.

Differences we could not avoid:

- **Replace-all is each language's own.** Deleting pairs mostly times the library's string replace, and those differ a lot: some search with vector instructions, some return the same string when there is nothing to delete. OCaml's standard library has no replace-all, so the repo has a small one-pass version with a `Buffer` ([`ocaml/src/valid_parentheses.ml`](ocaml/src/valid_parentheses.ml)); it copies the string even when nothing matches.
- **The stack is each language's usual one.** A growable array in C# (`Stack<char>`), Rust (`Vec`), Go (slice), Python (list) and TypeScript (array); an immutable linked list in F# and OCaml.
- **Characters differ.** Two bytes each in C# and F#, one in OCaml; Rust and Go decode UTF-8 as they read; Python and TypeScript hand out one-character strings.

**These results come from one machine. They are not a language ranking.** A language's speed depends on its runtime and on the problem; the complexity class matters more than the language.

## Licence

[MIT](LICENSE)
