using ZooMuseum.Domain.Entities;

namespace ZooMuseum.Application.Common;

public interface ISpecimenStore
{
    Task<Specimen?> FindByQrTokenAsync(string token, CancellationToken ct = default);
    Task<IReadOnlyList<Specimen>> SearchByKeywordAsync(string keyword, CancellationToken ct = default);
    Task<IReadOnlyList<Specimen>> ListOnDisplayAsync(CancellationToken ct = default);
}

public interface ISessionStore
{
    Task<VisitorSession> ResolveOrCreateAsync(long telegramUserId, CancellationToken ct = default);
    Task PersistAsync(VisitorSession session, CancellationToken ct = default);
}

public interface IAiResponder
{
    Task<string> GenerateAnswerAsync(
        string systemContext,
        string userQuestion,
        IEnumerable<(string user, string bot)> conversationHistory,
        CancellationToken ct = default);
}
