using FluentAssertions;
using LMU_DeltaRacing.Presentation.Models.Home;
using LMU_DeltaRacing.Presentation.Models.Rating;
using LMU_DeltaRacing.UI.Models;

namespace LMU_DeltaRacing.UI.Tests;

/// <summary>
/// Verifies the bars of the recent form on the home page.
/// </summary>
[TestClass]
public sealed class HomeFormLayoutTests
{
    [TestMethod]
    public void Gains_and_losses_share_one_scale_around_the_zero_line()
    {
        var layout = HomeFormLayout.Create([Race(30), Race(-10), Race(15)]);

        layout.Baseline.Should().Be("75%");
        layout.Columns.Select(column => column.Height).Should().Equal("75%", "25%", "37.5%");
        layout.Columns.Select(column => column.BarClass).Should().Equal("is-gain", "is-loss", "is-gain");
        layout.Columns.Select(column => column.Change).Should().Equal("+30", "−10", "+15");
        layout.Columns.Select(column => column.ChangeClass).Should().Equal("delta-gain", "delta-loss", "delta-gain");
    }

    [TestMethod]
    public void The_zero_line_is_at_the_edge_without_any_loss_or_any_gain()
    {
        HomeFormLayout.Create([Race(30), Race(15)]).Baseline.Should().Be("100%");
        HomeFormLayout.Create([Race(-30), Race(-15)]).Baseline.Should().Be("0%");
    }

    [TestMethod]
    public void A_race_that_is_not_rated_shows_a_dash_without_a_bar()
    {
        var layout = HomeFormLayout.Create([Race(12), Race(null)]);

        layout.HasRating.Should().BeTrue();
        layout.Columns[1].Change.Should().Be("—");
        layout.Columns[1].BarClass.Should().BeNull();
    }

    [TestMethod]
    public void A_change_shown_as_zero_has_no_color()
    {
        var column = HomeFormLayout.Create([Race(0.3), Race(20)]).Columns[0];

        column.Change.Should().Be("0");
        column.ChangeClass.Should().BeEmpty();
    }

    [TestMethod]
    public void Nothing_is_drawn_without_a_rated_race()
    {
        HomeFormLayout.Create([]).HasRating.Should().BeFalse();
        HomeFormLayout.Create([Race(null)]).HasRating.Should().BeFalse();
        HomeFormLayout.Create([Race(0)]).Columns.Should().ContainSingle().Which.Height.Should().Be("0%");
    }

    private static HomeFormRace Race(double? change)
    {
        var start = DateTimeOffset.FromUnixTimeSeconds(1760000000);
        return new HomeFormRace(
            new HomeFormEntry(null, start, "Spa", "Spa", "LMGT3", "Porsche", 3, HomeResultKind.Podium, null),
            change is { } points
                ? new RatingRaceEntry(null, start, "Spa", "LMGT3", "Porsche", HomeResultKind.Podium, "P3", 3, 21, 10.9, 1500, 1500, 1500 + points)
                : null);
    }
}
