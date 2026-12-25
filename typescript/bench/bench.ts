// Time both approaches on the shared inputs:  node dist/bench/bench.js <inputs-dir> <out.json>
import { deletePairs, matchWithStack } from "../src/brackets.js";
import { measure, readJson, writeResults, type Manifest } from "./harness.js";

type Input = { shape: string; n: number; text: string; expected: boolean };

const [dir, out] = process.argv.slice(2);
const m = readJson<Manifest>(dir, "manifest.json");
const approaches: Record<string, (s: string) => boolean> = { deletePairs, stack: matchWithStack };
const rows: object[] = [];

for (const approach of ["deletePairs", "stack"]) {
  const f = approaches[approach];
  for (const name of m.inputs[approach]) {
    const { shape, n, text, expected } = readJson<Input>(dir, m.files[name]);
    const call = () => (f(text) ? 1 : 0);
    if (text.length !== n || (call() === 1) !== expected) throw new Error(`wrong answer on ${name}`);
    const s = measure(call, m.protocol);
    rows.push({ approach, shape, n, ...s });
    console.log(`node     ${approach.padEnd(11)} ${shape.padEnd(6)} n=${String(n).padStart(7)} median=${String(s.median_ns).padStart(14)} ns runs=${s.runs}`);
  }
}
writeResults(out, rows);
