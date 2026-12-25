using System.Text.Json;
using System.Text.Json.Nodes;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Exporters.Json;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Reports;
using BenchmarkDotNet.Running;
using Perfolizer.Horology;
using ValidParentheses;

// Two modes, both with -c Release:
//   cross <inputs-dir> <out.json>  same inputs and protocol as the
//                                  other languages (bench/run-all.sh)
//   [BenchmarkDotNet arguments]    the C# timing curves for the video
if (args is ["cross", var inputs, var output])
{
    Cross.Run(inputs, output);
    return;
}
// A long warm-up (40 iterations of about 0.1 s) so every size is
// timed on .NET's optimized tier.
var job = Job.Default
    .WithLaunchCount(1)
    .WithWarmupCount(40)
    .WithIterationTime(TimeInterval.FromMilliseconds(100))
    .WithIterationCount(15);
var config = DefaultConfig.Instance
    .AddJob(job)
    .AddExporter(JsonExporter.Full)
    // every time in the printed summary table in one unit: microseconds
    .WithSummaryStyle(SummaryStyle.Default.WithTimeUnit(TimeUnit.Microsecond));
BenchmarkSwitcher.FromAssembly(typeof(NestedInput).Assembly)
    .Run(args, config);

static class Input
{
    // "((((...))))": one pair can be deleted per pass.
    public static string Nested(int n) =>
        new string('(', n / 2) + new string(')', n / 2);

    // "()()()...": one pass deletes everything.
    public static string Flat(int n) =>
        string.Concat(Enumerable.Repeat("()", n / 2));

    // Both approaches must call the input valid before it is timed.
    public static string Checked(string s) =>
        Brackets.DeletePairs(s) && Brackets.MatchWithStack(s)
            ? s
            : throw new InvalidOperationException("wrong answer");
}

[MemoryDiagnoser]
public class NestedInput
{
    string text = "";

    [Params(1_000, 2_000, 4_000, 8_000, 16_000)]
    public int N;

    [GlobalSetup]
    public void Setup() => text = Input.Checked(Input.Nested(N));

    [Benchmark(Baseline = true)]
    public bool DeletePairs() => Brackets.DeletePairs(text);

    [Benchmark]
    public bool MatchWithStack() => Brackets.MatchWithStack(text);
}

[MemoryDiagnoser]
public class FlatInput
{
    string text = "";

    [Params(1_000, 2_000, 4_000, 8_000, 16_000)]
    public int N;

    [GlobalSetup]
    public void Setup() => text = Input.Checked(Input.Flat(N));

    [Benchmark(Baseline = true)]
    public bool DeletePairs() => Brackets.DeletePairs(text);

    [Benchmark]
    public bool MatchWithStack() => Brackets.MatchWithStack(text);
}

static class Cross
{
    public static void Run(string dir, string outPath)
    {
        using var manifest = JsonDocument.Parse(
            File.ReadAllText(Path.Combine(dir, "manifest.json")));
        var root = manifest.RootElement;
        var rows = new JsonArray();
        foreach (var approach in root.GetProperty("inputs").EnumerateObject())
        {
            foreach (var name in approach.Value.EnumerateArray())
            {
                var file = root.GetProperty("files")
                    .GetProperty(name.GetString()!).GetString()!;
                using var input = JsonDocument.Parse(
                    File.ReadAllText(Path.Combine(dir, file)));
                var e = input.RootElement;
                string text = e.GetProperty("text").GetString()!;
                string shape = e.GetProperty("shape").GetString()!;
                int n = e.GetProperty("n").GetInt32();
                long want = e.GetProperty("expected").GetBoolean() ? 1 : 0;

                Func<long> call = approach.Name switch
                {
                    "deletePairs" => () => Brackets.DeletePairs(text) ? 1 : 0,
                    "stack" => () => Brackets.MatchWithStack(text) ? 1 : 0,
                    _ => throw new ArgumentException(approach.Name),
                };
                if (text.Length != n || call() != want)
                    throw new InvalidOperationException($"wrong at {file}");
                var stats = Harness.Measure(call, root.GetProperty("protocol"));
                rows.Add(Harness.Row(approach.Name, shape, n, stats));
                Console.WriteLine($"csharp {approach.Name,-11} {shape,-6} " +
                    $"n={n,7:N0} median={stats.MedianNs,14:N0} ns " +
                    $"runs={stats.Runs}");
            }
        }
        Harness.WriteResults(outPath, rows);
    }
}
