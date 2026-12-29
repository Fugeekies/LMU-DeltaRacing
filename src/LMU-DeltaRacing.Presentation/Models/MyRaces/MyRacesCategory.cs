namespace LMU_DeltaRacing.Presentation.Models.MyRaces;

/// <summary>
/// The rows of a category on a circuit, in the "my races" view.
/// </summary>
/// <param name="Category">The category.</param>
/// <param name="Records">The rows, most recent first.</param>
/// <param name="Races">The number of races: a qualifying session without a race is not one.</param>
/// <param name="BestRaceLap">The best lap of these races, when one was timed.</param>
public sealed record MyRacesCategory(
    string Category,
    IReadOnlyList<MyRaceRecord> Records,
    int Races,
    TimeSpan? BestRaceLap);
