using System.Globalization;
using LMU_DeltaRacing.Domain.Entities;
using LMU_DeltaRacing.Presentation.Models;
using LMU_DeltaRacing.Presentation.Models.DriversRanking;
using LMU_DeltaRacing.Presentation.Models.DrivingProfile;
using LMU_DeltaRacing.Presentation.Models.Home;
using LMU_DeltaRacing.Presentation.Models.Laps;
using LMU_DeltaRacing.Presentation.Models.MyRaces;
using LMU_DeltaRacing.Presentation.Models.Progression;
using LMU_DeltaRacing.Presentation.Models.RaceDetails;
using LMU_DeltaRacing.Presentation.Models.Rating;
using LMU_DeltaRacing.UI.Models;

namespace LMU_DeltaRacing.Benchmarks;

/// <summary>
/// Measures the calculations behind each dashboard page on the real history, repeated to simulate
/// longer careers. Each page recomputes them whenever the dashboard state changes.
/// </summary>
internal static class PresentationBenchmark
{
    /// <summary>
    /// Measures every page on the real history repeated <paramref name="factors"/> times.
    /// </summary>
    public static IReadOnlyList<BenchmarkSection> Run(IReadOnlyList<int> factors)
    {
        var withoutPractice = FixtureSessions.LoadAll()
            .Where(session => session.Kind != SessionKind.Practice)
            .ToArray();
        return [.. factors.Select(factor => MeasureViews(withoutPractice, factor)), MeasureLargestRace(withoutPractice)];
    }

    private static BenchmarkSection MeasureLargestRace(IReadOnlyList<Session> sessions)
    {
        // A classification depends on one session only: the largest real race is measured once.
        var largestRace = sessions
            .Where(session => session.Kind == SessionKind.Race)
            .MaxBy(session => session.Drivers.Sum(driver => driver.Laps.Count))!;
        var section = new BenchmarkSection(
            "Détail des courses, plus grosse course",
            $"Une seule course réelle, {largestRace.Drivers.Count} pilotes.");
        section.Measure("Déroulé", () => RaceStoryPresentation.Create(largestRace, largestRace.Drivers[0].Name)!.Laps.Count);
        section.Measure("Analyse tour par tour", () => LapAnalysisPresentation.Create(largestRace, largestRace.Drivers[0].Name)!.Laps.Count);
        section.Measure("Classement", () => RaceDetailsPresentation.CreateResults(largestRace, FixtureSessions.UserName).Count, 20, 51);
        return section;
    }

    private static BenchmarkSection MeasureViews(IReadOnlyList<Session> history, int factor)
    {
        var sessions = FixtureSessions.Scale(history, factor);
        var section = new BenchmarkSection(
            $"Calculs des vues, historique ×{factor}",
            $"{sessions.Count.ToString("N0", CultureInfo.InvariantCulture)} qualifications et courses, pilote « {FixtureSessions.UserName} »" +
            (factor == 1 ? string.Empty : ", l'historique réel étant répété et décalé dans le temps") +
            ". Ces calculs sont refaits par la page affichée à chaque changement d'état (import, fusion, changement de pilote).");
        var user = FixtureSessions.UserName;
        var frequencies = DriverProfile.CalculateFrequencies(sessions);
        var opponents = frequencies.Where(driver => driver.Name != user).Take(4).ToArray();
        var ratings = DriverRatings.Calculate(sessions);
        var rival = DriversRankingPresentation.CreateRivalries(sessions, user, ratings).MaxBy(rivalry => rivalry.SessionsFaced)!.Name;
        DriverMerge[] merges =
        [
            new(opponents[0].Name, opponents[1].Name),
            new(opponents[2].Name, opponents[3].Name)
        ];
        var selection = ProgressionPresentation.GetDefaultSelection(sessions, user)!;
        var chart = ProgressionPresentation.Create(
            sessions, user, selection.TrackVenue, selection.TrackCourse, selection.Category, ProgressionSettings.Default, TimeZoneInfo.Local);
        var records = MyRacesPresentation.CreateRecords(sessions, user);

        section.Measure("Fusions de pilotes appliquées (2 fusions)", () => DriverMerges.Apply(sessions, merges).Count);
        section.Measure("Fréquences des pilotes (Options)", () => DriverProfile.CalculateFrequencies(sessions).Count);
        section.Measure("Sessions en commun de deux pilotes (Options)", () => DriverMerges.CountSharedSessions(sessions, user, rival, merges));
        section.Measure("Accueil", () => HomePresentation.Create(sessions, user).RecentForm.Count);
        section.Measure("Mes courses : lignes", () => MyRacesPresentation.CreateRecords(sessions, user).Count);
        section.Measure("Mes courses : filtres et tri par circuit", () => records
            .GroupBy(record => (record.TrackVenue, record.TrackCourse))
            .Sum(circuit => MyRacesFilters.OrderRows(circuit).Count) + MyRacesFilters.GetTracks(records).Count);
        section.Measure("Classement des coureurs (cotes calculées à part)", () => DriversRankingPresentation.CreateRivalries(sessions, user, ratings).Count);
        section.Measure("Profil de conduite", () => DrivingProfilePresentation.Create(sessions, user)!.Sessions);
        section.Measure("Cote pilote : cotes de tous les pilotes", () => DriverRatings.Calculate(sessions).Races.Count);
        section.Measure("Cote pilote : page du pilote", () => DriverRatingPresentation.Create(sessions, user)!.Timeline.Count);
        section.Measure("Détail des courses : événements", () => RaceEventPresentation.CreateEvents(sessions, user).Count);
        section.Measure("Progression : circuits", () => ProgressionPresentation.GetCircuits(sessions, user).Count);
        section.Measure("Progression : courbes du circuit par défaut", () => ProgressionPresentation.Create(
            sessions, user, selection.TrackVenue, selection.TrackCourse, selection.Category, ProgressionSettings.Default, TimeZoneInfo.Local).Series.Count);
        section.Measure("Progression : géométrie SVG", () => ProgressionChartLayout.Create(chart, []).Series.Count);
        section.Measure("Progression : records et comparaison des sessions", () => PersonalRecordsPresentation.Create(
            sessions, user, selection.TrackVenue, selection.TrackCourse, selection.Category).Sessions.Count);
        return section;
    }
}
