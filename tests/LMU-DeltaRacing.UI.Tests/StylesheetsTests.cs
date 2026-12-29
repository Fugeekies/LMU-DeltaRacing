using System.Text.RegularExpressions;
using FluentAssertions;

namespace LMU_DeltaRacing.UI.Tests;

/// <summary>
/// Verifies that the application loads every stylesheet of the dashboard: a forgotten one gives no
/// error, only a page without its styles.
/// </summary>
[TestClass]
public sealed partial class StylesheetsTests
{
    private static readonly string[] Shared = ["base", "layout", "components", "tables", "filters"];

    [TestMethod]
    public void Every_stylesheet_of_the_dashboard_is_loaded_once()
    {
        var files = Directory.EnumerateFiles(Path.Combine(ProjectRoot(), "wwwroot", "dashboard"), "*.css")
            .Select(Path.GetFileNameWithoutExtension);

        LoadedStylesheets().Where(path => path.StartsWith("dashboard/", StringComparison.Ordinal))
            .Select(Path.GetFileNameWithoutExtension)
            .Should().BeEquivalentTo(files);
    }

    [TestMethod]
    public void Shared_stylesheets_come_before_the_pages_and_the_theme_comes_after()
    {
        var loaded = LoadedStylesheets();

        loaded[0].Should().Be("app.css");
        loaded.Skip(1).Take(Shared.Length).Should().Equal(Shared.Select(name => $"dashboard/{name}.css"));
        loaded.SkipWhile(path => path != "theme.css").Should().Equal("theme.css", "LMU-DeltaRacing.UI.styles.css");
    }

    [TestMethod]
    public void Stylesheets_hold_no_text_to_translate()
    {
        var texts = Directory.EnumerateFiles(Path.Combine(ProjectRoot(), "wwwroot", "dashboard"), "*.css")
            .SelectMany(file => GeneratedText().Matches(File.ReadAllText(file))
                .Select(match => $"{Path.GetFileName(file)}: {match.Value}"));

        texts.Should().BeEmpty("a text written in a stylesheet stays in one language: it belongs in Texts.resx");
    }

    private static string[] LoadedStylesheets() =>
        StylesheetLink().Matches(File.ReadAllText(Path.Combine(ProjectRoot(), "Components", "App.razor")))
            .Select(match => match.Groups[1].Value)
            .ToArray();

    [GeneratedRegex("""rel="stylesheet" href="@Assets\["([^"]+)"\]""")]
    private static partial Regex StylesheetLink();

    [GeneratedRegex("""content:\s*["'][^"']*\p{L}[^"']*["']""")]
    private static partial Regex GeneratedText();

    private static string ProjectRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "LMU-DeltaRacing.slnx")))
        {
            directory = directory.Parent;
        }

        return Path.Combine(
            directory?.FullName ?? throw new InvalidOperationException("LMU-DeltaRacing.slnx not found."),
            "src",
            "LMU-DeltaRacing.UI");
    }
}
