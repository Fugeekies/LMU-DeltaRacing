using System.Collections.Concurrent;
using DeltaRacing.Application.Abstractions;
using DeltaRacing.Domain.Entities;

namespace DeltaRacing.Infrastructure.Persistence;

/// <summary>
/// Stores sessions in memory for the current application process.
/// </summary>
public sealed class InMemorySessionRepository : ISessionRepository
{
    private readonly ConcurrentDictionary<Guid, Session> sessions = new();

    /// <inheritdoc />
    public bool TryAdd(Session session)
    {
        ArgumentNullException.ThrowIfNull(session);
        return sessions.TryAdd(session.Id, session);
    }

    /// <inheritdoc />
    public IReadOnlyCollection<Session> GetAll() => sessions.Values.ToArray();

    /// <inheritdoc />
    public void Clear() => sessions.Clear();

    /// <inheritdoc />
    public Session? GetById(Guid id) => sessions.GetValueOrDefault(id);
}
