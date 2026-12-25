/// A string of ( ) [ ] { } is valid when every opener is closed by the
/// same kind, in the right order, and nothing is left over.
/// The tail-recursive helpers compile to plain loops.
module ValidParentheses.Brackets

/// Delete "()", "[]" and "{}" until nothing changes:
/// O(n^2) time in the worst case, O(n) space.
let rec deletePairs (s: string) : bool =
    let shorter = s.Replace("()", "").Replace("[]", "").Replace("{}", "")
    if shorter.Length < s.Length then deletePairs shorter
    else shorter.Length = 0

/// One pass; the list holds the closers we are waiting for:
/// O(n) time, O(n) space.
let matchWithStack (s: string) : bool =
    let rec go i waiting =
        if i = s.Length then List.isEmpty waiting
        else
            match s[i] with
            | '(' -> go (i + 1) (')' :: waiting)
            | '[' -> go (i + 1) (']' :: waiting)
            | '{' -> go (i + 1) ('}' :: waiting)
            | c ->
                match waiting with
                | top :: rest when top = c -> go (i + 1) rest
                | _ -> false
    go 0 []
