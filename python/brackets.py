"""Valid parentheses.

A string of ( ) [ ] { } is valid when every opener is closed by the same kind, in the
right order, and nothing is left over.
"""


def delete_pairs(s: str) -> bool:
    """Delete "()", "[]" and "{}" until nothing changes: O(n^2) time in the worst case, O(n) space."""
    while True:
        before = len(s)
        s = s.replace("()", "").replace("[]", "").replace("{}", "")
        if len(s) == before:
            return before == 0


def match_with_stack(s: str) -> bool:
    """One pass; the stack holds the closers we are waiting for: O(n) time, O(n) space."""
    waiting = []
    for c in s:
        if c == "(":
            waiting.append(")")
        elif c == "[":
            waiting.append("]")
        elif c == "{":
            waiting.append("}")
        elif not waiting or waiting.pop() != c:
            return False
    return not waiting
