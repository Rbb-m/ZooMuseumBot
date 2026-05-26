using MediatR;

namespace ZooMuseum.Application.Common;

/// <summary>
/// Команды изменяют состояние, не возвращают данные напрямую.
/// </summary>
public interface IBotCommand : IRequest<BotReply> { }

/// <summary>
/// Запросы читают данные.
/// </summary>
public interface IBotQuery<TResult> : IRequest<TResult> { }

/// <summary>
/// Ответ бота, который будет отправлен пользователю.
/// </summary>
public sealed record BotReply(
    string Text,
    BotReplyKind Kind = BotReplyKind.Plain,
    IReadOnlyList<string[]>? KeyboardRows = null
);

public enum BotReplyKind { Plain, Markdown, WithKeyboard }
