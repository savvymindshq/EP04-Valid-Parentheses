using System.Text.Json;
using ValidParentheses;

namespace ValidParentheses.Tests;

public class BracketsTests
{
    const string Six = "()[]{}";

    record Case(string Name, string Text, bool Expected);

    static List<Case> LoadCases()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "cases.json");
        using var doc = JsonDocument.Parse(File.ReadAllText(path));
        var opts = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        return doc.RootElement.GetProperty("cases")
            .Deserialize<List<Case>>(opts)!;
    }

    // Every case in cases/cases.json, for both approaches.
    public static TheoryData<string, string> SharedCases()
    {
        var data = new TheoryData<string, string>();
        foreach (var c in LoadCases())
            foreach (var a in new[] { "deletePairs", "stack" })
                data.Add(a, c.Name);
        return data;
    }

    [Theory]
    [MemberData(nameof(SharedCases))]
    public void Shared_case(string approach, string name)
    {
        var c = LoadCases().Single(x => x.Name == name);
        bool got = approach == "deletePairs"
            ? Brackets.DeletePairs(c.Text)
            : Brackets.MatchWithStack(c.Text);
        Assert.Equal(c.Expected, got);
    }

    [Fact]
    public void Every_string_of_length_0_to_8()
    {
        // Exhaustive: all 6^0 + 6^1 + ... + 6^8 = 2,015,539 strings.
        // The valid ones can be counted on paper: with k pairs there
        // are Catalan(k) shapes and 3^k ways to pick the kinds, so
        // 1 + 3 + 18 + 135 + 1,134 = 1,291.
        int strings = 0, valid = 0, mismatches = 0;
        for (int n = 0; n <= 8; n++)
        {
            var text = new char[n];
            int total = (int)Math.Pow(6, n);
            for (int code = 0; code < total; code++, strings++)
            {
                for (int k = 0, c = code; k < n; k++, c /= 6)
                    text[k] = Six[c % 6];
                var s = new string(text);
                bool stack = Brackets.MatchWithStack(s);
                if (stack) valid++;
                if (stack != Brackets.DeletePairs(s)) mismatches++;
            }
        }
        Assert.Equal(0, mismatches);
        Assert.Equal(2_015_539, strings);
        Assert.Equal(1_291, valid);
    }

    [Fact]
    public void Ten_thousand_levels_deep()
    {
        var open = new string('(', 10_000);
        var close = new string(')', 10_000);
        Check(true, open + close);
        Check(false, open + close[1..]);
        Check(false, open + close + ")");
        Check(false, open + "]" + close[1..]);
    }

    [Fact]
    public void Random_strings_agree()
    {
        var rng = new Random(20261223);
        for (int k = 0; k < 100_000; k++)
        {
            var s = new string(rng.GetItems<char>(Six, rng.Next(0, 41)));
            Assert.Equal(Brackets.MatchWithStack(s),
                         Brackets.DeletePairs(s));
        }
    }

    [Fact]
    public void Random_valid_string_breaks_when_one_character_changes()
    {
        // Changing one character leaves one kind with one opener or
        // closer too many, so the result can never be valid.
        var rng = new Random(20261224);
        for (int k = 0; k < 10_000; k++)
        {
            var s = RandomValid(rng, rng.Next(1, 101));
            Check(true, s);
            int at = rng.Next(s.Length);
            char other = Six[rng.Next(6)];
            while (other == s[at]) other = Six[rng.Next(6)];
            Check(false, s[..at] + other + s[(at + 1)..]);
        }
    }

    static void Check(bool expected, string s)
    {
        Assert.Equal(expected, Brackets.DeletePairs(s));
        Assert.Equal(expected, Brackets.MatchWithStack(s));
    }

    // Open or close at random until every pair is placed.
    static string RandomValid(Random rng, int pairs)
    {
        var text = new List<char>();
        var closers = new Stack<char>();
        int left = pairs;
        while (left > 0 || closers.Count > 0)
        {
            bool open = closers.Count == 0
                || (left > 0 && rng.Next(2) == 0);
            if (open)
            {
                int kind = 2 * rng.Next(3);
                text.Add(Six[kind]);
                closers.Push(Six[kind + 1]);
                left--;
            }
            else text.Add(closers.Pop());
        }
        return new string(text.ToArray());
    }
}
