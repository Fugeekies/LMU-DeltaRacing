using LMU_DeltaRacing.Domain.Entities;
using LMU_DeltaRacing.Presentation.Localization;
using LMU_DeltaRacing.Presentation.Models.MyRaces;

namespace LMU_DeltaRacing.Presentation.Models.RaceDetails;

/// <summary>
/// Groups imported sessions into race events (practice, qualifying and race) for the
/// race-details page.
/// </summary>
/// <remarks>
/// LMU writes one file per session. On a given circuit, the sessions of one event follow each
/// other in the order practice → qualifying → race, a few minutes apart, while two events are
/// separated by at least half an hour after a race. A session therefore joins the current event
/// when it keeps that order and starts at most two hours after the previous session.
/// Several practice sessions of one event are merged into a single classification.
/// </remarks>
public static class RaceEventPresentation
{
    private static readonly TimeSpan MaximumGapInsideEvent = TimeSpan.FromHours(2);

    /// <summary>
    /// Maps each race and qualifying session to the identifier of its event, for the links that
    /// open race details on the event of a session.
    /// </summary>
    /// <param name="events">The events, as created by <see cref="CreateEvents"/>.</param>
    public static IReadOnlyDictionary<Guid, string> EventIdsBySession(IEnumerable<RaceEvent> events)
    {
        ArgumentNullException.ThrowIfNull(events);

        var eventIds = new Dictionary<Guid, string>();
        foreach (var raceEvent in events)
        {
            foreach (var session in new[] { raceEvent.Race, raceEvent.Qualifying }.OfType<Session>())
            {
                eventIds[session.Id] = raceEvent.Id;
            }
        }

        return eventIds;
    }

    /// <summary>
    /// Returns the event of a row of My races: the one of its race, or of its qualifying without
    /// race; <see langword="null"/> when the row is in no event.
    /// </summary>
    /// <param name="record">The row of My races.</param>
    /// <param name="eventIds">The events by session, from <see cref="EventIdsBySession"/>.</param>
    public static string? FindEventId(MyRaceRecord record, IReadOnlyDictionary<Guid, string> eventIds)
    {
        ArgumentNullException.ThrowIfNull(record);
        ArgumentNullException.ThrowIfNull(eventIds);

        return (record.RaceSessionId ?? record.QualifyingSessionId) is { } sessionId
            && eventIds.TryGetValue(sessionId, out var eventId)
                ? eventId
                : null;
    }

    /// <summary>
    /// Names the sessions of an event in the order they are driven, such as
    /// <c>Essais · Qualif · Course</c>, for the event list of race details.
    /// </summary>
    /// <param name="raceEvent">The event.</param>
    public static string SessionsLabel(RaceEvent raceEvent)
    {
        ArgumentNullException.ThrowIfNull(raceEvent);

        return string.Join(
            " · ",
            new[]
            {
                raceEvent.Practice is null ? null : Texts.Get("RaceDetails.EventPractice"),
                raceEvent.Qualifying is null ? null : Texts.Get("RaceDetails.EventQualifying"),
                raceEvent.Race is null ? null : Texts.Get("RaceDetails.EventRace")
            }.OfType<string>());
    }

    /// <summary>
    /// Creates the events in which the selected driver took part, most recent first.
    /// </summary>
    public static IReadOnlyList<RaceEvent> CreateEvents(IEnumerable<Session> sessions, string? userName)
    {
        ArgumentNullException.ThrowIfNull(sessions);

        var events = new List<RaceEvent>();
        foreach (var circuit in sessions
            .Where(session => session.Kind != SessionKind.Other)
            .GroupBy(session => new { session.TrackVenue, session.TrackCourse, session.TrackEvent }))
        {
            var current = new List<Session>();
            foreach (var session in circuit
                .OrderBy(session => session.StartedAt)
                .ThenBy(session => session.Kind)
                .ThenBy(session => session.Id))
            {
                if (current.Count > 0 && StartsNewEvent(current[^1], session))
                {
                    events.Add(CreateEvent(current));
                    current = [];
                }

                current.Add(session);
            }

            if (current.Count > 0)
            {
                events.Add(CreateEvent(current));
            }
        }

        return events
            .Where(raceEvent => raceEvent.Sessions.Any(session => DriverProfile.FindDriver(session, userName) is not null))
            .OrderByDescending(raceEvent => raceEvent.StartedAt)
            .ThenBy(raceEvent => raceEvent.Id, StringComparer.Ordinal)
            .ToArray();
    }

    private static bool StartsNewEvent(Session previous, Session next)
    {
        // SessionKind is declared in the order of an event; only practice sessions can follow one another.
        var keepsOrder = next.Kind > previous.Kind
            || (next.Kind == previous.Kind && next.Kind == SessionKind.Practice);
        return !keepsOrder || next.StartedAt - previous.StartedAt > MaximumGapInsideEvent;
    }

    private static RaceEvent CreateEvent(IReadOnlyList<Session> sessions)
    {
        var practices = sessions.Where(session => session.Kind == SessionKind.Practice).ToArray();
        var first = sessions[0];

        // Practice sessions are optional: identifying the event by them would change its links
        // whenever the option loading them is toggled.
        var reference = sessions.FirstOrDefault(session => session.Kind != SessionKind.Practice) ?? first;

        return new RaceEvent(
            reference.Id.ToString(),
            first.TrackVenue,
            first.TrackCourse,
            first.TrackEvent,
            first.StartedAt,
            sessions.FirstOrDefault(session => session.Kind == SessionKind.Race),
            sessions.FirstOrDefault(session => session.Kind == SessionKind.Qualifying),
            practices.Length switch
            {
                0 => null,
                1 => practices[0],
                _ => MergePractices(practices)
            },
            practices.Length);
    }

    /// <summary>
    /// Combines several practice sessions into one classification: every driver keeps all their
    /// laps, and drivers are ranked by best timed lap, overall and within their class.
    /// </summary>
    private static Session MergePractices(IReadOnlyList<Session> practices)
    {
        var drivers = practices
            .SelectMany(session => session.Drivers)
            .GroupBy(driver => driver.Name.Trim(), StringComparer.OrdinalIgnoreCase)
            .Select(group =>
            {
                var entries = group.ToArray();
                var laps = entries.SelectMany(driver => driver.Laps).ToArray();
                return new
                {
                    Template = entries[^1],
                    Laps = laps.Select((lap, index) => new Lap(index + 1, lap.Time, lap.Sectors, telemetry: lap.Telemetry)).ToArray(),
                    LapsCompleted = entries.Sum(driver => driver.LapsCompleted ?? driver.Laps.Count),
                    BestLap = laps.Where(lap => lap.Time.HasValue).Min(lap => lap.Time)
                };
            })
            .OrderBy(driver => driver.BestLap ?? TimeSpan.MaxValue)
            .ThenBy(driver => driver.Template.Name, StringComparer.OrdinalIgnoreCase)
            .ToArray();

        var classRanks = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        var mergedDrivers = drivers.Select((driver, index) =>
        {
            var carClass = driver.Template.CarClass.Trim();
            classRanks[carClass] = classRanks.TryGetValue(carClass, out var rank) ? rank + 1 : 1;
            return new Driver(
                driver.Template.Name,
                driver.Template.CarNumber,
                driver.Template.CarClass,
                driver.Template.TeamName,
                index + 1,
                driver.Laps,
                driver.Template.CarType,
                classPosition: classRanks[carClass],
                lapsCompleted: driver.LapsCompleted);
        });

        var first = practices[0];
        return new Session(
            first.Id,
            first.StartedAt,
            first.TrackVenue,
            first.TrackCourse,
            first.TrackEvent,
            "Practice",
            mergedDrivers,
            drivers.Length == 0 ? null : drivers.Max(driver => driver.LapsCompleted),
            first.TrackLength,
            practices.SelectMany(session => session.Events),
            first.Setting);
    }
}

/// <summary>
/// The practice, qualifying and race sessions of one event on one circuit.
/// </summary>
/// <param name="Id">A stable identifier, taken from the first session of the event.</param>
/// <param name="TrackVenue">The track venue.</param>
/// <param name="TrackCourse">The track layout.</param>
/// <param name="TrackEvent">The event name.</param>
/// <param name="StartedAt">The start time of the first session.</param>
/// <param name="Race">The race, when the event has one.</param>
/// <param name="Qualifying">The qualifying session, when the event has one.</param>
/// <param name="Practice">The practice classification, merged when there were several sessions.</param>
/// <param name="PracticeSessionCount">The number of practice sessions merged into <paramref name="Practice"/>.</param>
public sealed record RaceEvent(
    string Id,
    string TrackVenue,
    string TrackCourse,
    string TrackEvent,
    DateTimeOffset StartedAt,
    Session? Race,
    Session? Qualifying,
    Session? Practice,
    int PracticeSessionCount)
{
    /// <summary>
    /// Gets the sessions of the event, race first.
    /// </summary>
    public IEnumerable<Session> Sessions =>
        new[] { Race, Qualifying, Practice }.OfType<Session>();
}
