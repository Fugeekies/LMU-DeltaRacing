namespace LMU_DeltaRacing.Presentation.Models.MyRaces;

/// <summary>
/// Provides the circuit and category filters of the "my races" view.
/// </summary>
public static class MyRacesFilters
{
    /// <summary>
    /// Returns the circuit venues found in the records, once each, sorted by name.
    /// </summary>
    public static IReadOnlyList<string> GetTracks(IEnumerable<MyRaceRecord> records)
    {
        ArgumentNullException.ThrowIfNull(records);
        return records
            .Select(record => record.TrackVenue)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Order(StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }

    /// <summary>
    /// Returns the known WEC categories, always offered, followed by the unknown classes found in
    /// the records.
    /// </summary>
    public static IReadOnlyList<string> GetCategories(IEnumerable<MyRaceRecord> records)
    {
        ArgumentNullException.ThrowIfNull(records);
        return
        [
            .. CarCategory.Known,
            .. records
                .Select(record => record.Category)
                .Where(category => !CarCategory.Known.Contains(category))
                .Distinct(StringComparer.Ordinal)
                .Order(StringComparer.OrdinalIgnoreCase)
        ];
    }

    /// <summary>
    /// Orders the rows of a circuit by category, in the order of the category filter, then from the
    /// most recent to the oldest, so that the categories are not mixed in the table.
    /// </summary>
    public static IReadOnlyList<MyRaceRecord> OrderRows(IEnumerable<MyRaceRecord> records)
    {
        ArgumentNullException.ThrowIfNull(records);
        var materialized = records as IReadOnlyCollection<MyRaceRecord> ?? records.ToArray();
        var categories = GetCategories(materialized);
        return materialized
            .OrderBy(record => IndexOf(categories, record.Category))
            .ThenByDescending(record => record.StartedAt)
            .ToArray();
    }

    /// <summary>
    /// Splits the rows of a circuit by category, in the order of <see cref="OrderRows"/>, with what
    /// sums each category up.
    /// </summary>
    public static IReadOnlyList<MyRacesCategory> GroupByCategory(IEnumerable<MyRaceRecord> records) =>
        // OrderRows keeps each category together: grouping only splits them.
        OrderRows(records)
            .GroupBy(record => record.Category)
            .Select(category => new MyRacesCategory(
                category.Key,
                category.ToArray(),
                category.Count(record => record.RaceSessionId is not null),
                category.Min(record => record.RaceTime)))
            .ToArray();

    /// <summary>
    /// Keeps the records of the selected venue and category; an empty selection keeps them all.
    /// </summary>
    public static IReadOnlyList<MyRaceRecord> Apply(
        IEnumerable<MyRaceRecord> records,
        string? trackVenue,
        string? category)
    {
        ArgumentNullException.ThrowIfNull(records);
        return records
            .Where(record => string.IsNullOrEmpty(trackVenue)
                || string.Equals(record.TrackVenue, trackVenue, StringComparison.OrdinalIgnoreCase))
            .Where(record => string.IsNullOrEmpty(category)
                || string.Equals(record.Category, category, StringComparison.Ordinal))
            .ToArray();
    }

    private static int IndexOf(IReadOnlyList<string> categories, string category)
    {
        for (var index = 0; index < categories.Count; index++)
        {
            if (string.Equals(categories[index], category, StringComparison.Ordinal))
            {
                return index;
            }
        }

        return categories.Count;
    }
}
