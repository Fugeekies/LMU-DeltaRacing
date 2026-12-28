using System.Globalization;
using System.Reflection;
using LMU_DeltaRacing.Infrastructure.Parsing;

namespace LMU_DeltaRacing.Benchmarks;

/// <summary>
/// The series of benchmarks, one per category. Each one writes its measures in <c>artifacts/mesures-*.json</c>.
/// </summary>
[TestClass]
public sealed class LoadBenchmarkTests
{
    private static readonly IReadOnlyDictionary<string, string> BuildMetadata =
        Assembly.GetExecutingAssembly()
            .GetCustomAttributes<AssemblyMetadataAttribute>()
            .Where(attribute => attribute.Value is not null)
            .ToDictionary(attribute => attribute.Key, attribute => attribute.Value!, StringComparer.Ordinal);

    public TestContext TestContext { get; set; } = null!;

    /// <summary>
    /// The short series, run by the CI on every pull request: real files once, and pages up to ×10.
    /// </summary>
    [TestMethod]
    [TestCategory("Short")]
    public void Measure_short_series() =>
        Write("short", [.. ImportPipelineBenchmark.Run(directoryCopies: [1]), .. PresentationBenchmark.Run(factors: [1, 10])]);

    /// <summary>
    /// The long series: everything.
    /// </summary>
    [TestMethod]
    [TestCategory("Load")]
    public void Measure_long_series()
    {
        var years = GetBenchmarkYears();
        var sections = new LoadBenchmarkRunner(new XmlResultParser()).Run(years);
        var expectedSessionCount = (10L * 3 * 365 * years).ToString("N0", CultureInfo.InvariantCulture);

        Assert.IsTrue(
            sections[0].Details.Contains($"{expectedSessionCount} sessions.", StringComparison.Ordinal),
            $"The measures must include the expected {expectedSessionCount} sessions.");
        Write("load", sections);
    }

    /// <summary>
    /// Measures the import chain on the real result files only.
    /// </summary>
    [TestMethod]
    [TestCategory("Import")]
    public void Measure_import_pipeline() => Write("import", ImportPipelineBenchmark.Run(directoryCopies: [1, 5]));

    /// <summary>
    /// Measures the calculations of the dashboard pages only.
    /// </summary>
    [TestMethod]
    [TestCategory("Views")]
    public void Measure_view_calculations() => Write("views", PresentationBenchmark.Run(factors: [1, 10, 50]));

    private void Write(string series, IReadOnlyList<BenchmarkSection> sections)
    {
        Assert.IsTrue(sections.All(section => section.Measures.Count > 0), "Every section must have measures.");

        var directory = BuildMetadata["MeasuresDirectory"];
        var path = Path.Combine(directory, $"mesures-{series}.json");
        Directory.CreateDirectory(directory);
        File.WriteAllText(path, BenchmarkMeasuresFile.Serialize(sections));

        TestContext.WriteLine($"Mesures : {path}");
        foreach (var section in sections)
        {
            TestContext.WriteLine(string.Empty);
            TestContext.WriteLine(section.Title);
            foreach (var measure in section.Measures)
            {
                TestContext.WriteLine(string.Create(
                    CultureInfo.InvariantCulture,
                    $"  {measure.Name} : médiane {measure.Median:N3} ms, P95 {measure.P95:N3} ms, minimum {measure.Min:N3} ms"));
            }
        }
    }

    private static int GetBenchmarkYears()
    {
        var value = BuildMetadata["BenchmarkYears"];
        if (!int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out var years)
            || years is not (2 or 5 or 10))
        {
            throw new InvalidOperationException(
                $"BenchmarkYears must be one of 2, 5, or 10; received '{value}'.");
        }

        return years;
    }
}
