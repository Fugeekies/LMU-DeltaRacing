using System.Globalization;
using LMU_DeltaRacing.Presentation.Models;
using LMU_DeltaRacing.Presentation.Models.MyRaces;

namespace LMU_DeltaRacing.Benchmarks;

internal static class MyRacesBenchmark
{
    private static readonly int[] RecordCounts = [1_000, 10_000, 50_000];

    public static IReadOnlyList<BenchmarkSection> Run() =>
        RecordCounts.Select(recordCount =>
        {
            var records = CreateRecords(recordCount);
            var section = new BenchmarkSection(
                $"Opérations de la vue Mes courses, {recordCount.ToString("N0", CultureInfo.InvariantCulture)} courses",
                "Historique synthétique de 20 circuits et cinq catégories, généré avant les mesures.");
            section.Measure("Tri par date décroissante", () => Sort(records));
            section.Measure("Groupement circuit / catégorie", () => Group(records));
            section.Measure("Filtre par circuit", () => FilterTrack(records));
            section.Measure("Filtre par catégorie", () => FilterCategory(records));
            section.Measure("Filtres circuit + catégorie", () => FilterTrackAndCategory(records));
            return section;
        }).ToArray();

    private static MyRaceRecord[] CreateRecords(int count)
    {
        var records = new MyRaceRecord[count];
        var start = DateTimeOffset.UnixEpoch;
        for (var index = 0; index < count; index++)
        {
            var track = index % 20;
            var category = index % Categories.Length;
            var startedAt = start.AddSeconds(index);
            records[index] = new MyRaceRecord(
                $"Circuit {track:D2}",
                $"Layout {track % 4}",
                $"Event {index / 60:D5}",
                startedAt,
                Categories[category],
                $"#{index % 200:D3} · Team",
                TimeSpan.FromSeconds(100 + index % 20),
                null,
                null,
                TimeSpan.FromSeconds(110 + index % 25),
                null,
                8,
                TimeSpan.FromSeconds(1320 + index % 90));
        }

        return records;
    }

    private static readonly string[] Categories = ["Hypercar", "LMP2", "LMP3", "LMGTE", "LMGT3"];

    private static int Sort(MyRaceRecord[] records) =>
        records.OrderByDescending(record => record.StartedAt).ToArray().Length;

    private static int Group(MyRaceRecord[] records) =>
        records
            .GroupBy(record => new { record.TrackVenue, record.Category })
            .Select(group => group.Count())
            .ToArray()
            .Length;

    private static int FilterTrack(MyRaceRecord[] records) =>
        records.Where(record => record.TrackVenue == "Circuit 03").ToArray().Length;

    private static int FilterCategory(MyRaceRecord[] records) =>
        records.Where(record => record.Category == "LMGT3").ToArray().Length;

    private static int FilterTrackAndCategory(MyRaceRecord[] records) =>
        records
            .Where(record => record.TrackVenue == "Circuit 03" && record.Category == "LMGT3")
            .ToArray()
            .Length;
}
