using System.Diagnostics;

static long Square(int value) => (long)value * value;

var mode = args.FirstOrDefault()?.ToLowerInvariant() ?? "demo";

if (mode == "benchmark")
{
    RunBenchmark();
    return;
}

RunDemo();

void RunDemo()
{
    var input = new[] { 1, 2, 3, 4, 5 };
    var output = SquareSequential(input);

    Console.WriteLine("Input:  [" + string.Join(", ", input) + "]");
    Console.WriteLine("Output: [" + string.Join(", ", output) + "]");
    Console.WriteLine();
    Console.WriteLine("Run `benchmark` to compare sequential vs parallel performance.");
}

void RunBenchmark()
{
    var sizes = new[] { 1_000, 100_000, 1_000_000, 10_000_000 };

    Console.WriteLine("TA2 Performance Benchmark");
    Console.WriteLine(new string('-', 28));

    foreach (var size in sizes)
    {
        var input = Enumerable.Range(1, size).ToArray();

        var sequential = Measure(() => SquareSequential(input));
        var parallel = Measure(() => SquareParallel(input));

        Console.WriteLine($"Input size: {size:N0}");
        Console.WriteLine($"  Sequential: {sequential.Elapsed.TotalMilliseconds:N2} ms");
        Console.WriteLine($"  Parallel  : {parallel.Elapsed.TotalMilliseconds:N2} ms");
        Console.WriteLine($"  Same order : {sequential.Result.SequenceEqual(parallel.Result)}");
        Console.WriteLine();
    }
}

static (TimeSpan Elapsed, long[] Result) Measure(Func<long[]> action)
{
    var sw = Stopwatch.StartNew();
    var result = action();
    sw.Stop();
    return (sw.Elapsed, result);
}

static long[] SquareSequential(int[] input)
{
    var output = new long[input.Length];
    for (var i = 0; i < input.Length; i++)
    {
        output[i] = Square(input[i]);
    }
    return output;
}

static long[] SquareParallel(int[] input)
{
    var output = new long[input.Length];
    Parallel.For(0, input.Length, i => output[i] = Square(input[i]));
    return output;
}
