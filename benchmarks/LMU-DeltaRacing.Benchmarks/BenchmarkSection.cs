using System.Diagnostics;

namespace LMU_DeltaRacing.Benchmarks;

/// <summary>
/// One table of the report: measures of the same subject or data set.
/// </summary>
internal sealed class BenchmarkSection(string title, string details)
{
    private readonly List<BenchmarkMeasure> measures = [];

    public string Title { get; } = title;

    public string Details { get; set; } = details;

    public IReadOnlyList<BenchmarkMeasure> Measures => measures;

    /// <summary>
    /// Runs an operation without measuring it (warm-up), then measures it several times. The operation
    /// returns the number of processed items, which keeps the JIT from discarding the work.
    /// </summary>
    public void Measure(string name, Func<int> action, int warmupIterations = 2, int iterations = 20)
    {
        for (var iteration = 0; iteration < warmupIterations; iteration++)
        {
            _ = action();
        }

        var samples = new BenchmarkSample[iterations];
        for (var iteration = 0; iteration < iterations; iteration++)
        {
            samples[iteration] = BenchmarkSample.Take(action);
        }

        Add(name, samples);
    }

    /// <summary>
    /// Measures an asynchronous operation.
    /// </summary>
    public void Measure(string name, Func<Task<int>> action, int warmupIterations = 1, int iterations = 10) =>
        Measure(name, () => action().GetAwaiter().GetResult(), warmupIterations, iterations);

    /// <summary>
    /// Adds an operation measured by the caller.
    /// </summary>
    public void Add(string name, IReadOnlyCollection<BenchmarkSample> samples)
    {
        var elapsed = samples.Select(sample => sample.Milliseconds).Order().ToArray();
        var allocated = samples.Select(sample => sample.AllocatedBytes).Order().ToArray();
        measures.Add(new BenchmarkMeasure(
            name,
            elapsed[elapsed.Length / 2],
            elapsed[(int)((elapsed.Length - 1) * 0.95)],
            elapsed[0],
            allocated[allocated.Length / 2]));
    }
}

/// <summary>
/// The result of an operation: durations in milliseconds, and the median of the allocated memory.
/// </summary>
internal sealed record BenchmarkMeasure(string Name, double Median, double P95, double Min, long AllocatedBytes);

/// <summary>
/// One run of an operation.
/// </summary>
internal readonly record struct BenchmarkSample(double Milliseconds, long AllocatedBytes)
{
    public static BenchmarkSample Take(Func<int> action)
    {
        // Total allocations (all threads), so that parallel operations are measured too.
        var allocatedBefore = GC.GetTotalAllocatedBytes(precise: true);
        var timer = Stopwatch.StartNew();
        _ = action();
        timer.Stop();
        return new BenchmarkSample(
            timer.Elapsed.TotalMilliseconds,
            Math.Max(0, GC.GetTotalAllocatedBytes(precise: true) - allocatedBefore));
    }
}
