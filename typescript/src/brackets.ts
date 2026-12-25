// Valid parentheses. A string of ( ) [ ] { } is valid when every opener
// is closed by the same kind, in the right order, and nothing is left over.

// Delete "()", "[]" and "{}" until nothing changes:
// O(n^2) time in the worst case, O(n) space.
export function deletePairs(s: string): boolean {
  for (;;) {
    const before = s.length;
    s = s.replaceAll("()", "").replaceAll("[]", "").replaceAll("{}", "");
    if (s.length === before) return before === 0;
  }
}

// One pass; the stack holds the closers we are waiting for:
// O(n) time, O(n) space.
export function matchWithStack(s: string): boolean {
  const waiting: string[] = [];
  for (const c of s) {
    if (c === "(") waiting.push(")");
    else if (c === "[") waiting.push("]");
    else if (c === "{") waiting.push("}");
    else if (waiting.pop() !== c) return false; // pop() on [] is undefined
  }
  return waiting.length === 0;
}
