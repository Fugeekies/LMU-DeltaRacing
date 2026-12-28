using System.Globalization;
using System.Runtime.InteropServices;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace LMU_DeltaRacing.Benchmarks;

/// <summary>
/// Writes measures in the common format of CI-Tools, whose <c>benchmark-report</c> action makes the report.
/// </summary>
internal static class BenchmarkMeasuresFile
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        // The file is read by a script, never embedded in a page: accents stay readable.
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    public static string Serialize(IEnumerable<BenchmarkSection> sections) =>
        JsonSerializer.Serialize(
            new
            {
                project = "LMU-DeltaRacing",
                date = DateTimeOffset.Now.ToString("yyyy-MM-dd'T'HH:mm:sszzz", CultureInfo.InvariantCulture),
                runtime = RuntimeInformation.FrameworkDescription,
                os = RuntimeInformation.OSDescription,
                processors = Environment.ProcessorCount,
                sections = sections.Select(section => new
                {
                    title = section.Title,
                    details = section.Details,
                    measures = section.Measures.Select(measure => new
                    {
                        name = measure.Name,
                        median_ms = measure.Median,
                        p95_ms = measure.P95,
                        min_ms = measure.Min,
                        allocated_bytes = measure.AllocatedBytes
                    })
                })
            },
            Options);
}
