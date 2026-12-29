using System.Globalization;
using LMU_DeltaRacing.Presentation.Localization;
using LMU_DeltaRacing.Presentation.Models;

namespace LMU_DeltaRacing.UI.Models;

/// <summary>
/// A tile of the driving profile: the rate of the driver against the one of the other drivers.
/// </summary>
/// <param name="Rate">The rate of the driver, already formatted.</param>
/// <param name="OthersRate">The rate of the others, already formatted.</param>
/// <param name="CssClass">The color class: fewer incidents than the others is good news.</param>
/// <param name="Difference">How much fewer or more, or <see langword="null"/> when there is no difference to tell.</param>
/// <param name="Reference">What the difference is measured against, or <see langword="null"/> without a comparison.</param>
/// <param name="Width">The width of the driver's bar, as a CSS percentage.</param>
/// <param name="OthersWidth">The width of the others' bar, on the same scale.</param>
public sealed record DrivingComparison(
    string Rate,
    string OthersRate,
    string CssClass,
    string? Difference,
    string? Reference,
    string Width,
    string OthersWidth)
{
    /// <summary>
    /// Compares a rate with the one of the others. A missing rate is unknown: it is not compared.
    /// </summary>
    public static DrivingComparison Create(double? rate, double? others)
    {
        var highest = Math.Max(rate ?? 0, others ?? 0);
        var (difference, reference) = Describe(rate, others);
        return new DrivingComparison(
            DisplayFormat.Average(rate),
            DisplayFormat.Average(others),
            rate is null || others is null ? "delta-unavailable" : rate <= others ? "delta-best" : "delta-loss",
            difference,
            reference,
            MeasureBar.FormatWidth(rate, highest),
            MeasureBar.FormatWidth(others, highest));
    }

    private static (string? Difference, string? Reference) Describe(double? rate, double? others)
    {
        if (rate is not { } value || others is not { } reference)
        {
            return (null, null);
        }

        // Nothing is a percentage of zero: only more or as many can be told.
        if (reference == 0)
        {
            return value == 0
                ? (null, Texts.Get("DrivingProfile.SameAsOthers"))
                : (Texts.Get("DrivingProfile.More"), Texts.Get("DrivingProfile.ThanOthers"));
        }

        var percent = Math.Round((value / reference - 1) * 100, MidpointRounding.AwayFromZero);
        return percent == 0
            ? (null, Texts.Get("DrivingProfile.SameAsOthers"))
            : (percent < 0
                    ? Texts.Format("DrivingProfile.PercentFewer", -percent)
                    : Texts.Format("DrivingProfile.PercentMore", percent),
                Texts.Get("DrivingProfile.ThanOthers"));
    }
}

/// <summary>
/// The bar next to a value of the driving profile tables.
/// </summary>
/// <param name="Width">The width of the bar, as a CSS percentage of the highest value of its group.</param>
/// <param name="IsWorst">Whether the value is the highest of a group of several lines.</param>
public sealed record MeasureBar(string Width, bool IsWorst)
{
    /// <summary>
    /// Returns the bars of a group of lines, in their order. A missing value has an empty bar.
    /// </summary>
    public static IReadOnlyList<MeasureBar> CreateGroup(IReadOnlyCollection<double?> values)
    {
        ArgumentNullException.ThrowIfNull(values);

        var highest = values.Max() ?? 0;
        return values
            .Select(value => new MeasureBar(
                FormatWidth(value, highest),
                values.Count > 1 && highest > 0 && value == highest))
            .ToArray();
    }

    internal static string FormatWidth(double? value, double highest) =>
        string.Create(CultureInfo.InvariantCulture, $"{(highest > 0 ? Math.Round((value ?? 0) / highest * 100, 3) : 0)}%");
}
