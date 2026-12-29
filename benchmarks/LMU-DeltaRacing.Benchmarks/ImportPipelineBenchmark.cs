using System.Globalization;
using LMU_DeltaRacing.Application.Services;
using LMU_DeltaRacing.Infrastructure.Parsing;
using LMU_DeltaRacing.Infrastructure.Persistence;
using LMU_DeltaRacing.Infrastructure.Watching;
using LMU_DeltaRacing.Presentation.Services;
using LMU_DeltaRacing.UI.Logging;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace LMU_DeltaRacing.Benchmarks;

/// <summary>
/// Measures the import chain on the real result files: parsing, import from disk and the full
/// startup load of the dashboard data service.
/// </summary>
internal static class ImportPipelineBenchmark
{
    /// <summary>
    /// Measures the parsing, then the import of the real files repeated <paramref name="directoryCopies"/> times.
    /// </summary>
    public static IReadOnlyList<BenchmarkSection> Run(IReadOnlyList<int> directoryCopies)
    {
        var files = FixtureSessions.Files;
        return [MeasureParsing(files), .. directoryCopies.Select(copies => MeasureImport(files, copies))];
    }

    private static BenchmarkSection MeasureParsing(IReadOnlyList<string> files)
    {
        var parser = new XmlResultParser();
        var contents = files.Select(File.ReadAllBytes).ToArray();
        var section = new BenchmarkSection(
            "Parsing des fichiers réels",
            $"Les {files.Count} fichiers XML anonymisés de `assets/demo-results` (essais, qualifications et courses), lus en mémoire avant les mesures.");

        foreach (var (label, suffix) in new[] { ("Essais", "P"), ("Qualification", "Q"), ("Course", "R") })
        {
            var ofType = files
                .Select((file, index) => (File: file, Bytes: contents[index]))
                .Where(entry => Path.GetFileNameWithoutExtension(entry.File)[^2] == suffix[0])
                .OrderBy(entry => entry.Bytes.Length)
                .ToArray();
            var median = ofType[ofType.Length / 2];
            var largest = ofType[^1];
            section.Measure($"Fichier {label} médian ({FormatSize(median.Bytes.Length)})", () => Parse(parser, median.Bytes), 20, 51);
            section.Measure($"Plus gros fichier {label} ({FormatSize(largest.Bytes.Length)})", () => Parse(parser, largest.Bytes), 20, 51);
        }

        section.Measure(
            $"Les {files.Count} fichiers, l'un après l'autre ({FormatSize(contents.Sum(bytes => (long)bytes.Length))})",
            () => contents.Sum(bytes => Parse(parser, bytes)),
            iterations: 10);
        return section;
    }

    private static BenchmarkSection MeasureImport(IReadOnlyList<string> files, int copies)
    {
        var fileCount = (files.Count * copies).ToString("N0", CultureInfo.InvariantCulture);
        var section = new BenchmarkSection(
            $"Import depuis le disque, {fileCount} fichiers",
            "« Chargement complet » mesure `DashboardDataService` du démarrage jusqu'à la fin de l'import initial " +
            "(liste des fichiers, import, fusions, fréquences des pilotes), sans surveillance." +
            (copies == 1 ? string.Empty : $" Les fichiers réels sont dupliqués {copies} fois, avec un lieu propre à chaque copie, pour simuler un historique plus long."));
        // A long history takes seconds per run: fewer runs.
        var iterations = copies == 1 ? 10 : 5;
        var directory = CreateResultsDirectory(files, copies);
        try
        {
            var paths = Directory.GetFiles(directory, "*.xml");
            section.Measure("Import fichier par fichier, sans essais", () => ImportSequentially(paths, importPractice: false), 1, iterations);
            section.Measure("Chargement complet, sans essais", () => LoadDashboardAsync(directory, importPractice: false), 1, iterations);
            section.Measure("Chargement complet, avec essais", () => LoadDashboardAsync(directory, importPractice: true), 1, iterations);
            section.Measure("Chargement complet, sans essais, 2 fusions", () => LoadDashboardAsync(directory, importPractice: false, withMerges: true), 1, iterations);
            section.Measure("Chargement complet, sans essais, journal JSON (Debug)", () => LoadDashboardAsync(directory, importPractice: false, withLog: true), 1, iterations);
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }

        return section;
    }

    private static int Parse(XmlResultParser parser, byte[] content)
    {
        using var stream = new MemoryStream(content, writable: false);
        return parser.Parse(stream).Drivers.Count;
    }

    private static int ImportSequentially(IEnumerable<string> paths, bool importPractice)
    {
        var repository = new InMemorySessionRepository();
        var importer = new SessionImportService(
            new XmlResultParser(),
            repository,
            NullLogger<SessionImportService>.Instance,
            () => importPractice);
        foreach (var path in paths)
        {
            importer.ImportFile(path);
        }

        return repository.GetAll().Count;
    }

    private static async Task<int> LoadDashboardAsync(string directory, bool importPractice, bool withMerges = false, bool withLog = false)
    {
        var settingsPath = Path.Combine(Path.GetTempPath(), $"lmu-benchmark-{Guid.NewGuid():N}.json");
        var logPath = Path.ChangeExtension(settingsPath, ".log");
        // The log of the dashboard, at its default level, or no log at all.
        var logProvider = withLog ? new JsonFileLoggerProvider(logPath, LogLevel.Debug) : null;
        var loggerFactory = logProvider is null
            ? NullLoggerFactory.Instance
            : LoggerFactory.Create(logging => logging.SetMinimumLevel(LogLevel.Trace).AddProvider(logProvider));
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["LMU:ResultsDirectory"] = directory,
                ["LMU:UserName"] = FixtureSessions.UserName,
                ["LMU:WatchResultsOnStartup"] = "false",
                // Two merges of fixture drivers, so that merges are applied during the load.
                ["LMU:DriverMerges:0:From"] = withMerges ? "Driver Gina" : null,
                ["LMU:DriverMerges:0:To"] = withMerges ? "Driver Tristan" : null,
                ["LMU:DriverMerges:1:From"] = withMerges ? "Driver Katia" : null,
                ["LMU:DriverMerges:1:To"] = withMerges ? "Driver Zacharie" : null
            })
            .Build();
        var repository = new InMemorySessionRepository();
        var importer = new SessionImportService(
            new XmlResultParser(),
            repository,
            loggerFactory.CreateLogger<SessionImportService>(),
            () => importPractice);
        var service = new DashboardDataService(
            configuration,
            importer,
            repository,
            loggerFactory.CreateLogger<DashboardDataService>(),
            loggerFactory.CreateLogger<ResultsDirectoryWatcher>(),
            new DashboardSettingsStore(configuration, settingsPath));
        try
        {
            var loaded = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            service.StateChanged += () =>
            {
                if (!service.Snapshot.IsStartupImportRunning)
                {
                    loaded.TrySetResult();
                }
            };

            await service.StartAsync(CancellationToken.None);
            await loaded.Task;
            return service.Snapshot.Sessions.Count;
        }
        finally
        {
            await service.DisposeAsync();
            File.Delete(settingsPath);
            loggerFactory.Dispose();
            // A provider given as an instance is not disposed by the factory.
            logProvider?.Dispose();
            File.Delete(logPath);
        }
    }

    private static string CreateResultsDirectory(IReadOnlyList<string> files, int copies)
    {
        var directory = Path.Combine(Path.GetTempPath(), $"lmu-benchmark-{Guid.NewGuid():N}");
        Directory.CreateDirectory(directory);
        for (var copy = 0; copy < copies; copy++)
        {
            foreach (var file in files)
            {
                // Each copy gets its own venue: an exact copy would be skipped as a duplicate session,
                // and the benchmark would no longer measure a real history of this size.
                File.WriteAllText(
                    Path.Combine(directory, $"{copy:D2}-{Path.GetFileName(file)}"),
                    File.ReadAllText(file).Replace("<TrackVenue>", $"<TrackVenue>{copy:D2} ", StringComparison.Ordinal));
            }
        }

        return directory;
    }

    private static string FormatSize(long bytes) =>
        bytes < 1024 * 1024
            ? $"{(bytes / 1024d).ToString("N0", CultureInfo.InvariantCulture)} Ko"
            : $"{(bytes / 1024d / 1024d).ToString("N1", CultureInfo.InvariantCulture)} Mo";
}
