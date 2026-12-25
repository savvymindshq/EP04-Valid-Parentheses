// Time both approaches on the shared inputs:
//   dotnet run -c Release --project bench -- <inputs-dir> <out.json>
open System.Text.Json.Nodes
open ValidParentheses.Brackets

[<EntryPoint>]
let main argv =
    let dir, out = argv[0], argv[1]
    use manifest = Harness.readJson dir "manifest.json"
    let root = manifest.RootElement
    let approaches = dict [ "deletePairs", deletePairs; "stack", matchWithStack ]
    let rows = JsonArray()
    for approach in [ "deletePairs"; "stack" ] do
        for name in root.GetProperty("inputs").GetProperty(approach).EnumerateArray() do
            use input = Harness.readJson dir (root.GetProperty("files").GetProperty(name.GetString()).GetString())
            let e = input.RootElement
            let text = e.GetProperty("text").GetString()
            let shape, n = e.GetProperty("shape").GetString(), e.GetProperty("n").GetInt32()
            let want = if e.GetProperty("expected").GetBoolean() then 1L else 0L
            let f = approaches[approach]
            let call () = if f text then 1L else 0L
            if text.Length <> n || call () <> want then failwithf "wrong answer on %s" (name.GetString())
            Harness.record rows approach shape n call (root.GetProperty "protocol")
    Harness.writeResults out rows
    0
