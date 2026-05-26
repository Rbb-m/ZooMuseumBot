using System.Collections.Concurrent;
using ZooMuseum.Application.Common;
using ZooMuseum.Domain.Entities;

namespace ZooMuseum.Infrastructure.Persistence;

internal sealed class InMemorySessionStore : ISessionStore
{
    private readonly ConcurrentDictionary<long, VisitorSession> _sessions = new();

    public Task<VisitorSession> ResolveOrCreateAsync(long telegramUserId, CancellationToken ct = default)
    {
        var session = _sessions.GetOrAdd(telegramUserId, uid => VisitorSession.Begin(uid));
        return Task.FromResult(session);
    }

    public Task PersistAsync(VisitorSession session, CancellationToken ct = default)
    {
        _sessions[session.TelegramUserId] = session;
        return Task.CompletedTask;
    }
}
