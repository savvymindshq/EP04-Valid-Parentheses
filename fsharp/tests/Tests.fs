module ValidParentheses.Tests

open System
open System.Collections.Generic
open System.IO
open System.Text.Json
open Xunit
open ValidParentheses.Brackets

type Case = { Name: string; Text: string; Expected: bool }

let private six = "()[]{}"

let private cases =
    let path = Path.Combine(AppContext.BaseDirectory, "cases.json")
    use doc = JsonDocument.Parse(File.ReadAllText path)
    [ for c in doc.RootElement.GetProperty("cases").EnumerateArray() ->
        { Name = c.GetProperty("name").GetString()
          Text = c.GetProperty("text").GetString()
          Expected = c.GetProperty("expected").GetBoolean() } ]

let private approaches = dict [ "deletePairs", deletePairs; "stack", matchWithStack ]

let private check (expected: bool) (s: string) =
    Assert.Equal(expected, deletePairs s)
    Assert.Equal(expected, matchWithStack s)

let sharedCases () : obj[] seq =
    seq { for c in cases do for a in [ "deletePairs"; "stack" ] -> [| box a; box c.Name |] }

[<Theory; MemberData(nameof sharedCases)>]
let ``shared case`` (approach: string, name: string) =
    let c = cases |> List.find (fun x -> x.Name = name)
    Assert.Equal(c.Expected, approaches[approach] c.Text)

[<Fact>]
let ``every string of length 0 to 7`` () =
    let mutable strings, valid, mismatches = 0, 0, 0
    for n in 0..7 do
        let text = Array.zeroCreate<char> n
        for code in 0 .. pown 6 n - 1 do
            let mutable c = code
            for k in 0 .. n - 1 do
                text[k] <- six[c % 6]
                c <- c / 6
            let s = String text
            let stack = matchWithStack s
            if stack then valid <- valid + 1
            if stack <> deletePairs s then mismatches <- mismatches + 1
            strings <- strings + 1
    Assert.Equal(0, mismatches)
    Assert.Equal(335_923, strings)
    Assert.Equal(157, valid)

[<Fact>]
let ``ten thousand levels deep`` () =
    let opened, closed = String('(', 10_000), String(')', 10_000)
    check true (opened + closed)
    check false (opened + closed.Substring 1)
    check false (opened + closed + ")")
    check false (opened + "]" + closed.Substring 1)

/// Open or close at random until every pair is placed.
let private randomValid (rng: Random) pairs =
    let text = ResizeArray<char>()
    let closers = Stack<char>()
    let mutable left = pairs
    while left > 0 || closers.Count > 0 do
        if closers.Count = 0 || (left > 0 && rng.Next 2 = 0) then
            let kind = 2 * rng.Next 3
            text.Add six[kind]
            closers.Push six[kind + 1]
            left <- left - 1
        else
            text.Add(closers.Pop())
    String(text.ToArray())

[<Fact>]
let ``random strings agree`` () =
    let rng = Random 20261223
    for _ in 1..100_000 do
        let s = String(rng.GetItems(six.AsSpan(), rng.Next(0, 41)))
        Assert.Equal(matchWithStack s, deletePairs s)

[<Fact>]
let ``random valid string breaks when one character changes`` () =
    let rng = Random 20261224
    for _ in 1..10_000 do
        let s = randomValid rng (rng.Next(1, 101))
        check true s
        let at = rng.Next s.Length
        let others = six.Replace(string s[at], "")
        check false (s.Substring(0, at) + string others[rng.Next 5] + s.Substring(at + 1))
