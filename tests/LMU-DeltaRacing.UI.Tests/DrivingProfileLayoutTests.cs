using FluentAssertions;
using LMU_DeltaRacing.UI.Models;

namespace LMU_DeltaRacing.UI.Tests;

/// <summary>
/// Verifies the comparison tiles and the measure bars of the driving profile.
/// </summary>
[TestClass]
public sealed class DrivingProfileLayoutTests
{
    [TestMethod]
    public void Fewer_incidents_than_the_others_is_good_news()
    {
        var tile = DrivingComparison.Create(15, 20);

        tile.Rate.Should().Be("15.0");
        tile.OthersRate.Should().Be("20.0");
        tile.CssClass.Should().Be("delta-best");
        tile.Difference.Should().Be("25 % de moins");
        tile.Reference.Should().Be("que les autres");
        tile.Width.Should().Be("75%");
        tile.OthersWidth.Should().Be("100%");
    }

    [TestMethod]
    public void More_incidents_than_the_others_is_bad_news()
    {
        var tile = DrivingComparison.Create(30, 20);

        tile.CssClass.Should().Be("delta-loss");
        tile.Difference.Should().Be("50 % de plus");
        tile.Width.Should().Be("100%");
        tile.OthersWidth.Should().Be("66.667%");
    }

    [TestMethod]
    public void The_difference_comes_from_the_exact_rates_and_not_from_the_displayed_ones()
    {
        // Displayed as 0.5 and 1.7, which would give 71 %.
        DrivingComparison.Create(0.46, 1.74).Difference.Should().Be("74 % de moins");
    }

    [TestMethod]
    public void A_difference_that_rounds_to_zero_reads_as_equal()
    {
        foreach (var rate in new[] { 20, 20.05, 19.95 })
        {
            var tile = DrivingComparison.Create(rate, 20);

            tile.Difference.Should().BeNull();
            tile.Reference.Should().Be("Autant que les autres");
        }
    }

    [TestMethod]
    public void No_percentage_is_given_against_others_without_any_incident()
    {
        var some = DrivingComparison.Create(2, 0);
        some.Difference.Should().Be("Plus");
        some.Reference.Should().Be("que les autres");
        some.CssClass.Should().Be("delta-loss");
        some.OthersWidth.Should().Be("0%");

        var none = DrivingComparison.Create(0, 0);
        none.Reference.Should().Be("Autant que les autres");
        none.CssClass.Should().Be("delta-best");
        none.Width.Should().Be("0%");
        none.OthersWidth.Should().Be("0%");
    }

    [TestMethod]
    public void A_missing_rate_shows_a_dash_and_no_comparison()
    {
        var tile = DrivingComparison.Create(null, 20);

        tile.Rate.Should().Be("—");
        tile.CssClass.Should().Be("delta-unavailable");
        tile.Difference.Should().BeNull();
        tile.Reference.Should().BeNull();
        tile.Width.Should().Be("0%");
        tile.OthersWidth.Should().Be("100%");
    }

    [TestMethod]
    public void Bars_share_the_scale_of_their_group_and_the_longest_stands_out()
    {
        var bars = MeasureBar.CreateGroup([5, 20, null, 0]);

        bars.Select(bar => bar.Width).Should().Equal("25%", "100%", "0%", "0%");
        bars.Select(bar => bar.IsWorst).Should().Equal(false, true, false, false);
    }

    [TestMethod]
    public void A_line_alone_or_without_any_value_does_not_stand_out()
    {
        MeasureBar.CreateGroup([20]).Should().Equal(new MeasureBar("100%", false));
        MeasureBar.CreateGroup([0, null]).Should().OnlyContain(bar => !bar.IsWorst && bar.Width == "0%");
        MeasureBar.CreateGroup([]).Should().BeEmpty();
    }
}
