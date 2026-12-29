using FluentAssertions;
using LMU_DeltaRacing.Presentation.Models;

namespace LMU_DeltaRacing.Presentation.Tests;

/// <summary>
/// Verifies the value formats shared by the dashboard pages.
/// </summary>
[TestClass]
public sealed class DisplayFormatTests
{
    /// <summary>
    /// Verifies lap, total and delta times, and the dash shown for a missing value.
    /// </summary>
    [TestMethod]
    public void Times_use_invariant_formats_and_a_dash_when_missing()
    {
        DisplayFormat.Lap(TimeSpan.FromSeconds(122.451)).Should().Be("2:02.451");
        DisplayFormat.Lap(null).Should().Be("—");
        DisplayFormat.TotalTime(TimeSpan.FromSeconds(1501.432)).Should().Be("25:01.432");
        DisplayFormat.TotalTime(TimeSpan.FromSeconds(3725.5)).Should().Be("1:02:05.500");
        DisplayFormat.TotalTime(null).Should().Be("—");
        DisplayFormat.Delta(TimeSpan.FromSeconds(-0.245)).Should().Be("-0.245s");
        DisplayFormat.Delta(TimeSpan.FromSeconds(0.102)).Should().Be("+0.102s");
        DisplayFormat.Delta(TimeSpan.Zero).Should().Be("0.000s");
        DisplayFormat.Delta(null).Should().Be("—");
    }

    /// <summary>
    /// Verifies that a top speed is shown in km/h and a spread of lap times with a ± sign.
    /// </summary>
    [TestMethod]
    public void Speeds_and_deviations_use_point_decimals()
    {
        DisplayFormat.Speed(263.06).Should().Be("263.1 km/h");
        DisplayFormat.Speed(null).Should().Be("—");
        DisplayFormat.Deviation(TimeSpan.FromSeconds(0.4123)).Should().Be("±0.412s");
        DisplayFormat.Deviation(null).Should().Be("—");
    }

    /// <summary>
    /// Verifies that minutes and seconds are both shown from one minute.
    /// </summary>
    [TestMethod]
    public void Minutes_give_minutes_and_seconds()
    {
        DisplayFormat.Minutes(TimeSpan.FromSeconds(532)).Should().Be("8 min 52 s");
        DisplayFormat.Minutes(TimeSpan.FromSeconds(62)).Should().Be("1 min 02 s");
        DisplayFormat.Minutes(TimeSpan.FromSeconds(42)).Should().Be("42 s");
    }

    /// <summary>
    /// Verifies that a time lost keeps its tenths under a minute only, and never reads "60.0 s".
    /// </summary>
    [TestMethod]
    public void Time_lost_keeps_its_tenths_under_a_minute()
    {
        DisplayFormat.TimeLost(TimeSpan.FromSeconds(2.94)).Should().Be("2.9 s");
        DisplayFormat.TimeLost(TimeSpan.FromSeconds(59.94)).Should().Be("59.9 s");
        DisplayFormat.TimeLost(TimeSpan.FromSeconds(59.96)).Should().Be("1 min 00 s");
        DisplayFormat.TimeLost(TimeSpan.FromSeconds(76.8)).Should().Be("1 min 16 s");
    }

    [TestMethod]
    public void Positions_use_french_ordinals()
    {
        DisplayFormat.Position(1).Should().Be("1er");
        DisplayFormat.Position(2).Should().Be("2e");
        DisplayFormat.Position(11).Should().Be("11e");
        DisplayFormat.Position(21).Should().Be("21e");
        DisplayFormat.Position(null).Should().Be("—");
    }

    /// <summary>
    /// Verifies the number formats of the home dashboard: narrow no-break space between thousands,
    /// point decimals.
    /// </summary>
    [TestMethod]
    public void Numbers_use_narrow_space_thousands_and_point_decimals()
    {
        DisplayFormat.Count(1342).Should().Be("1 342");
        DisplayFormat.Count(null).Should().Be("—");
        DisplayFormat.Average(8.44).Should().Be("8.4");
        DisplayFormat.Signed(0.94, "0.0").Should().Be("+0.9");
        DisplayFormat.Signed(-0.4, "0.0").Should().Be("−0.4");
        DisplayFormat.Signed(0, "0").Should().Be("0");
        DisplayFormat.Distance(6120.4).Should().Be("6 120 km");
        DisplayFormat.Duration(41 * 3600 + 37 * 60 + 12).Should().Be("41:37");
        DisplayFormat.Percent(0.0574).Should().Be("5.7 %");
    }

    /// <summary>
    /// Verifies the rating formats: whole points, and a change rounded before its sign is chosen,
    /// so that a change below half a point never reads "+0".
    /// </summary>
    [TestMethod]
    public void Ratings_are_shown_in_whole_points()
    {
        DisplayFormat.Rating(1567.6).Should().Be("1 568");
        DisplayFormat.Rating(null).Should().Be("—");
        DisplayFormat.RatingChange(12.5).Should().Be("+13");
        DisplayFormat.RatingChange(-4.4).Should().Be("−4");
        DisplayFormat.RatingChange(0.3).Should().Be("0");
        DisplayFormat.RatingChange(-0.3).Should().Be("0");
    }

    /// <summary>
    /// Verifies that dates are shown in local time.
    /// </summary>
    [TestMethod]
    public void Dates_are_shown_in_local_time()
    {
        var startedAt = new DateTimeOffset(2026, 10, 16, 19, 0, 0, TimeSpan.Zero);
        var local = startedAt.ToLocalTime();

        DisplayFormat.DateTime(startedAt).Should().Be(local.ToString("dd/MM/yyyy HH:mm", System.Globalization.CultureInfo.InvariantCulture));
        DisplayFormat.Day(startedAt).Should().Be(local.ToString("dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture));
    }
}
