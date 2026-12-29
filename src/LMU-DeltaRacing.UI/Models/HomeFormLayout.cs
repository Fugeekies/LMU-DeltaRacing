using System.Globalization;
using LMU_DeltaRacing.Presentation.Models;
using LMU_DeltaRacing.Presentation.Models.Home;

namespace LMU_DeltaRacing.UI.Models;

/// <summary>
/// One race of the recent form, ready to be drawn.
/// </summary>
/// <param name="Race">The race.</param>
/// <param name="Change">The rating change, already formatted, or a dash for a race that is not rated.</param>
/// <param name="ChangeClass">The CSS class of the change, empty when the rating did not move.</param>
/// <param name="BarClass">The CSS class of the bar, or <see langword="null"/> without a bar.</param>
/// <param name="Height">The height of the bar, as a CSS percentage of the chart.</param>
public sealed record HomeFormColumn(HomeFormEntry Race, string Change, string ChangeClass, string? BarClass, string Height);

/// <summary>
/// Lays out the recent form of the home page: one bar per race, up for the rating won and down for the
/// rating lost, all on the same scale.
/// </summary>
/// <param name="Baseline">The distance from the top of the chart to its zero line, as a CSS percentage.</param>
/// <param name="HasRating">Whether at least one race is rated: without any, there is nothing to draw.</param>
/// <param name="Columns">The races, in the order of the form.</param>
public sealed record HomeFormLayout(string Baseline, bool HasRating, IReadOnlyList<HomeFormColumn> Columns)
{
    /// <summary>
    /// Returns the bars of the recent form.
    /// </summary>
    public static HomeFormLayout Create(IReadOnlyList<HomeFormRace> races)
    {
        ArgumentNullException.ThrowIfNull(races);

        var changes = races.Where(race => race.Rating is not null).Select(race => race.Rating!.Delta).ToArray();
        // The zero line moves with the races shown, so that gains and losses share one scale and fill the height.
        var highest = Math.Max(0, changes.DefaultIfEmpty().Max());
        var span = highest - Math.Min(0, changes.DefaultIfEmpty().Min());
        return new HomeFormLayout(
            FormatPercent(span > 0 ? highest / span : 0.5),
            changes.Length > 0,
            races.Select(race => CreateColumn(race, span)).ToArray());
    }

    private static HomeFormColumn CreateColumn(HomeFormRace race, double span)
    {
        if (race.Rating is not { } rating)
        {
            return new HomeFormColumn(race.Entry, DisplayFormat.Missing, string.Empty, null, "0%");
        }

        // A change shown as 0 carries no color, whatever its decimals.
        var points = Math.Round(rating.Delta, MidpointRounding.AwayFromZero);
        return new HomeFormColumn(
            race.Entry,
            DisplayFormat.RatingChange(rating.Delta),
            points > 0 ? "delta-gain" : points < 0 ? "delta-loss" : string.Empty,
            rating.Delta > 0 ? "is-gain" : rating.Delta < 0 ? "is-loss" : null,
            FormatPercent(span > 0 ? Math.Abs(rating.Delta) / span : 0));
    }

    private static string FormatPercent(double share) =>
        string.Create(CultureInfo.InvariantCulture, $"{Math.Round(share * 100, 3)}%");
}
