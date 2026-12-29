using System.Diagnostics;
using System.Globalization;
using LMU_DeltaRacing.Infrastructure.Parsing;

namespace LMU_DeltaRacing.Benchmarks;

internal sealed class LoadBenchmarkRunner(XmlResultParser parser)
{
    private const int SessionsPerBatch = 300;
    private const int DiskIterations = 5;
    private static readonly int[] DiskBatchSizes = [10, 100, 500, 1000, 2000, 5000];

    public IReadOnlyList<BenchmarkSection> Run(int years)
    {
        var phases = SyntheticResultXml.CreatePhaseStreams();
        return
        [
            RunInMemory(phases, years),
            RunDiskBatches(phases),
            .. MyRacesBenchmark.Run(),
            .. ImportPipelineBenchmark.Run(directoryCopies: [1, 5]),
            .. PresentationBenchmark.Run(factors: [1, 10, 50])
        ];
    }

    private BenchmarkSection RunInMemory(IReadOnlyList<PhaseStream> phases, int years)
    {
        var targetSessions = checked(10 * 3 * 365 * years);
        var peakWorkingSetBytes = 0L;
        var batches = new List<BenchmarkSample>();
        var sessionCount = 0;

        // Warm-up, not counted.
        _ = ParseBatch(phases, SessionsPerBatch);
        while (sessionCount < targetSessions)
        {
            var size = Math.Min(SessionsPerBatch, targetSessions - sessionCount);
            batches.Add(BenchmarkSample.Take(() => ParseBatch(phases, size)));
            sessionCount += size;

            using var process = Process.GetCurrentProcess();
            peakWorkingSetBytes = Math.Max(peakWorkingSetBytes, process.WorkingSet64);
        }

        var sessionsPerSecond = sessionCount / (batches.Sum(batch => batch.Milliseconds) / 1000);
        var section = new BenchmarkSection(
            "Parsing de XML synthétiques en mémoire",
            string.Create(
                CultureInfo.InvariantCulture,
                $"Simulation : 10 courses/jour × 3 phases × 365 jours × {years} ans = {sessionCount:N0} sessions. ") +
            "Chaque XML contient 10 pilotes, leurs tours et trois secteurs par tour ; chaque résultat analysé est libéré avant le suivant. " +
            string.Create(
                CultureInfo.InvariantCulture,
                $"Débit : {sessionsPerSecond:N0} sessions/s. Allocations cumulées : {ToMebibytes(batches.Sum(batch => batch.AllocatedBytes)):N1} Mio. ") +
            string.Create(
                CultureInfo.InvariantCulture,
                $"Pic mémoire observé (working set, relevé après chaque lot) : {ToMebibytes(peakWorkingSetBytes):N1} Mio."));

        // The last batch may be smaller (5 years): it counts in the throughput, not in the table.
        section.Add($"Lot de {SessionsPerBatch} sessions", batches.Take(targetSessions / SessionsPerBatch).ToArray());
        return section;
    }

    private int ParseBatch(IReadOnlyList<PhaseStream> phases, int count)
    {
        for (var index = 0; index < count; index++)
        {
            var phase = phases[index % phases.Count];
            phase.Stream.Position = 0;
            _ = parser.Parse(phase.Stream);
        }

        return count;
    }

    private BenchmarkSection RunDiskBatches(IReadOnlyList<PhaseStream> phases)
    {
        var section = new BenchmarkSection(
            "Lots de XML synthétiques sur disque",
            $"À chaque exécution ({DiskIterations} par lot, après une de chauffe), les fichiers sont écrits dans un nouveau répertoire temporaire, analysés puis supprimés.");
        foreach (var fileCount in DiskBatchSizes)
        {
            var generation = new List<BenchmarkSample>();
            var parsing = new List<BenchmarkSample>();
            for (var iteration = 0; iteration <= DiskIterations; iteration++)
            {
                var directory = Path.Combine(Path.GetTempPath(), $"lmu-load-{Guid.NewGuid():N}");
                Directory.CreateDirectory(directory);
                try
                {
                    var written = BenchmarkSample.Take(() => WriteFiles(phases, directory, fileCount));
                    var parsed = BenchmarkSample.Take(() => ParseFiles(directory));
                    if (iteration > 0)
                    {
                        generation.Add(written);
                        parsing.Add(parsed);
                    }
                }
                finally
                {
                    Directory.Delete(directory, recursive: true);
                }
            }

            var label = fileCount.ToString("N0", CultureInfo.InvariantCulture);
            section.Add($"Génération de {label} fichiers", generation);
            section.Add($"Parsing de {label} fichiers", parsing);
        }

        return section;
    }

    private static int WriteFiles(IReadOnlyList<PhaseStream> phases, string directory, int fileCount)
    {
        for (var index = 0; index < fileCount; index++)
        {
            File.WriteAllBytes(Path.Combine(directory, $"{index:D4}.xml"), phases[index % phases.Count].Bytes);
        }

        return fileCount;
    }

    private int ParseFiles(string directory)
    {
        var count = 0;
        foreach (var filePath in Directory.EnumerateFiles(directory, "*.xml"))
        {
            using var stream = File.OpenRead(filePath);
            _ = parser.Parse(stream);
            count++;
        }

        return count;
    }

    private static double ToMebibytes(long bytes) => bytes / 1024d / 1024d;

    internal sealed record PhaseStream(byte[] Bytes, MemoryStream Stream);
}
