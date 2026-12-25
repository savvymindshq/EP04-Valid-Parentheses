import assert from "node:assert/strict";
import { readFileSync } from "node:fs";
import { test } from "node:test";
import { deletePairs, matchWithStack } from "../src/brackets.js";

type Case = { name: string; text: string; expected: boolean };

// dist/test/ -> repo root
const casesUrl = new URL("../../../cases/cases.json", import.meta.url);
const cases: Case[] = JSON.parse(readFileSync(casesUrl, "utf8")).cases;
const approaches = { deletePairs, stack: matchWithStack };
const six = "()[]{}";

function check(expected: boolean, s: string) {
  assert.equal(deletePairs(s), expected);
  assert.equal(matchWithStack(s), expected);
}

for (const c of cases) {
  for (const [name, f] of Object.entries(approaches)) {
    test(`${name}: ${c.name}`, () => {
      assert.equal(f(c.text), c.expected);
    });
  }
}

test("every string of length 0 to 7", () => {
  let strings = 0, valid = 0;
  for (let n = 0; n <= 7; n++) {
    for (let code = 0; code < 6 ** n; code++, strings++) {
      let s = "";
      for (let k = 0, c = code; k < n; k++, c = Math.floor(c / 6)) s += six[c % 6];
      const stack = matchWithStack(s);
      if (stack) valid++;
      if (stack !== deletePairs(s)) assert.fail(`mismatch on ${s}`);
    }
  }
  assert.equal(strings, 335_923);
  assert.equal(valid, 157);
});

test("ten thousand levels deep", () => {
  const opened = "(".repeat(10_000), closed = ")".repeat(10_000);
  check(true, opened + closed);
  check(false, opened + closed.slice(1));
  check(false, opened + closed + ")");
  check(false, opened + "]" + closed.slice(1));
});

// A small seeded generator (mulberry32): the standard one takes no seed.
function seeded(seed: number) {
  return (below: number) => {
    seed = (seed + 0x6d2b79f5) | 0;
    let t = Math.imul(seed ^ (seed >>> 15), 1 | seed);
    t = (t + Math.imul(t ^ (t >>> 7), 61 | t)) ^ t;
    return ((t ^ (t >>> 14)) >>> 0) % below;
  };
}

test("random strings agree", () => {
  const next = seeded(20261223);
  for (let k = 0; k < 100_000; k++) {
    let s = "";
    for (let n = next(41); n > 0; n--) s += six[next(6)];
    assert.equal(deletePairs(s), matchWithStack(s));
  }
});

// Open or close at random until every pair is placed.
function randomValid(next: (below: number) => number, pairs: number) {
  let s = "";
  const closers: string[] = [];
  while (pairs > 0 || closers.length > 0) {
    if (closers.length === 0 || (pairs > 0 && next(2) === 0)) {
      const kind = 2 * next(3);
      s += six[kind];
      closers.push(six[kind + 1]);
      pairs--;
    } else s += closers.pop();
  }
  return s;
}

test("random valid string breaks when one character changes", () => {
  const next = seeded(20261224);
  for (let k = 0; k < 10_000; k++) {
    const s = randomValid(next, 1 + next(100));
    check(true, s);
    const at = next(s.length);
    const other = six[(six.indexOf(s[at]) + 1 + next(5)) % 6];
    check(false, s.slice(0, at) + other + s.slice(at + 1));
  }
});
