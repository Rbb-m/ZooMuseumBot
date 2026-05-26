using MediatR;
using ZooMuseum.Application.Common;

namespace ZooMuseum.Application.Conversation;

// ── Команда ──────────────────────────────────────────────────────────────────

public sealed record WelcomeVisitorCommand(long TelegramUserId, string? FirstName)
    : IBotCommand;

// ── Обработчик ───────────────────────────────────────────────────────────────

public sealed class WelcomeVisitorHandler(ISessionStore sessions)
    : IRequestHandler<WelcomeVisitorCommand, BotReply>
{
    public async Task<BotReply> Handle(WelcomeVisitorCommand cmd, CancellationToken ct)
    {
        await sessions.ResolveOrCreateAsync(cmd.TelegramUserId, ct);

        var greeting = string.IsNullOrWhiteSpace(cmd.FirstName)
            ? "Добро пожаловать в Зоологический музей! 🦁"
            : $"Привет, {cmd.FirstName}! Добро пожаловать в Зоологический музей! 🦁";

        var text =
            $"{greeting}\n\n" +
            "Я — цифровой помощник музея. Вот что я умею:\n\n" +
            "🔍 *Поиск экспоната* — просто напишите название животного\n" +
            "📷 *QR-код* — наведите на метку у витрины\n" +
            "🤖 *Вопросы* — спросите что угодно о коллекции\n" +
            "📋 *FAQ* — частые вопросы о музее";

        string[][] keyboard =
        [
            ["🔍 Поиск экспоната", "📋 FAQ"],
            ["📞 Связаться с сотрудником"]
        ];

        return new BotReply(text, BotReplyKind.WithKeyboard, keyboard);
    }
}
