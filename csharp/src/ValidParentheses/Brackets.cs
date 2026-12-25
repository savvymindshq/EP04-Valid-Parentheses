namespace ValidParentheses;

// A string of ( ) [ ] { } is valid when every opener is
// closed by the same kind, in the right order, with nothing
// left over.
public static class Brackets
{
    // Delete "()", "[]" and "{}" until nothing changes:
    // O(n^2) time in the worst case, O(n) space.
    public static bool DeletePairs(string s)
    {
        int before;
        do
        {
            before = s.Length;
            s = s.Replace("()", "");
            s = s.Replace("[]", "");
            s = s.Replace("{}", "");
        } while (s.Length < before);
        return s.Length == 0;
    }

    // One pass; the stack holds the closers we wait for:
    // O(n) time, O(n) space.
    public static bool MatchWithStack(string s)
    {
        var waiting = new Stack<char>();
        foreach (char c in s)
        {
            if (c == '(') waiting.Push(')');
            else if (c == '[') waiting.Push(']');
            else if (c == '{') waiting.Push('}');
            else if (waiting.Count == 0 || waiting.Pop() != c)
                return false;
        }
        return waiting.Count == 0;
    }
}
