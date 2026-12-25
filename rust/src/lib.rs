//! A string of ( ) [ ] { } is valid when every opener is closed by the same kind, in the right
//! order, and nothing is left over.

/// Delete "()", "[]" and "{}" until nothing changes: O(n²) time in the worst case, O(n) space.
pub fn delete_pairs(text: &str) -> bool {
    let mut s = text.to_string();
    loop {
        let before = s.len();
        s = s.replace("()", "").replace("[]", "").replace("{}", "");
        if s.len() == before {
            return s.is_empty();
        }
    }
}

/// One pass; the stack holds the closers we are waiting for: O(n) time, O(n) space.
pub fn match_with_stack(text: &str) -> bool {
    let mut waiting = Vec::new();
    for c in text.chars() {
        match c {
            '(' => waiting.push(')'),
            '[' => waiting.push(']'),
            '{' => waiting.push('}'),
            _ => {
                if waiting.pop() != Some(c) {
                    return false;
                }
            }
        }
    }
    waiting.is_empty()
}
