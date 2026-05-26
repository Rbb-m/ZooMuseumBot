using Telegram.Bot;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;
using ZooMuseum.Application.Common;

namespace ZooMuseum.Infrastructure.TelegramPipeline;

/// <summary>
/// Преобразует BotReply в реальные вызовы Telegram Bot API.
/// Отделён от диспетчера, чтобы Application-слой не зависел от Telegram SDK.
/// </summary>
public sealed class TelegramOutbox(ITelegramBotClient bot)
{
    public async Task DeliverAsync(long chatId, BotReply reply, CancellationToken ct = default)
    {
        switch (reply.Kind)
        {
            case BotReplyKind.WithKeyboard when reply.KeyboardRows is not null:
                await bot.SendMessage(
                    chatId: chatId,
                    text: reply.Text,
                    parseMode: ParseMode.Markdown,
                    replyMarkup: BuildKeyboard(reply.KeyboardRows),
                    cancellationToken: ct);
                break;

            case BotReplyKind.Markdown:
                await bot.SendMessage(
                    chatId: chatId,
                    text: reply.Text,
                    parseMode: ParseMode.Markdown,
                    cancellationToken: ct);
                break;

            default:
                await bot.SendMessage(
                    chatId: chatId,
                    text: reply.Text,
                    cancellationToken: ct);
                break;
        }
    }

    private static ReplyKeyboardMarkup BuildKeyboard(IReadOnlyList<string[]> rows)
    {
        var keyboard = rows.Select(row => row.Select(label => new KeyboardButton(label)));
        return new ReplyKeyboardMarkup(keyboard) { ResizeKeyboard = true };
    }
}
