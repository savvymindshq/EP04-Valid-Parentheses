"""Write the benchmark inputs once, so every language times identical data.

    python3 bench/gen_inputs.py        -> bench/inputs/manifest.json + one JSON file per input

Two shapes, both valid strings, so both approaches always do their full work:
  nested-n   n/2 openers, then n/2 closers: "((((...))))". One pair can be deleted per pass: the worst case for deletePairs.
  flat-n     "()" repeated n/2 times: "()()()...". One pass deletes everything: the best case for deletePairs.
"""
import json
from pathlib import Path

PROBLEM = "valid-parentheses"
SHAPES = {"nested": lambda n: "(" * (n // 2) + ")" * (n // 2), "flat": lambda n: "()" * (n // 2)}
SIZES = {"nested": [1_000, 2_000, 4_000, 8_000, 16_000], "flat": [1_000, 8_000, 16_000]}
APPROACHES = ["deletePairs", "stack"]
PROTOCOL = {
    "warmup": "repeat for at least 1.0 s and at least 2 calls, so JIT runtimes (.NET tiered compilation, V8, PyPy) reach optimized code before timing",
    "measure": "time each call; stop at (>= 5 runs and >= 0.5 s) or (>= 3 runs and >= 3.0 s) or 1000 runs",
    "warmup_min_calls": 2, "warmup_target_calls": 1_000_000_000, "warmup_max_s": 1.0,
    "min_runs": 5, "target_s": 0.5, "slow_min_runs": 3, "slow_total_s": 3.0, "max_runs": 1000,
}
OUT = Path(__file__).resolve().parent / "inputs"


def main():
    OUT.mkdir(exist_ok=True)
    names = []
    for shape, sizes in SIZES.items():
        for n in sizes:
            name = f"{shape}-{n}"
            text = SHAPES[shape](n)
            assert len(text) == n
            (OUT / f"{name}.json").write_text(json.dumps({"shape": shape, "n": n, "text": text, "expected": True}, separators=(",", ":")))
            names.append(name)
    manifest = {"problem": PROBLEM, "inputs": {a: names for a in APPROACHES}, "files": {x: f"{x}.json" for x in names}, "protocol": PROTOCOL}
    (OUT / "manifest.json").write_text(json.dumps(manifest, indent=1))
    print(f"wrote {len(names)} inputs to {OUT}")


if __name__ == "__main__":
    main()
