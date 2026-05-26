namespace ZooMuseum.Domain.Entities;

/// <summary>
/// Сессия посетителя — хранит историю диалога для контекстных AI-ответов.
/// </summary>
public sealed class VisitorSession
{
    public Guid Id { get; private init; } = Guid.NewGuid();
    public long TelegramUserId { get; private init; }
    public List<DialogTurn> History { get; private init; } = [];
    public DateTime LastActivityAt { get; private set; } = DateTime.UtcNow;

    public static VisitorSession Begin(long telegramUserId) => new()
    {
        TelegramUserId = telegramUserId
    };

    public void AppendTurn(string userText, string botReply)
    {
        History.Add(new DialogTurn(userText, botReply, DateTime.UtcNow));
        LastActivityAt = DateTime.UtcNow;

        // Держим не более 10 обменов для экономии токенов
        if (History.Count > 10)
            History.RemoveAt(0);
    }

    public IReadOnlyList<DialogTurn> RecentTurns(int count = 5) =>
        History.TakeLast(count).ToList().AsReadOnly();
}

public sealed record DialogTurn(string UserText, string BotReply, DateTime OccurredAt);
