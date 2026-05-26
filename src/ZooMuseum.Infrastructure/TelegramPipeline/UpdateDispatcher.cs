using MediatR;
using Telegram.Bot.Types;
using ZooMuseum.Application.Common;
using ZooMuseum.Application.Conversation;
using ZooMuseum.Application.Exhibits;
using ZooMuseum.Domain.Enums;

namespace ZooMuseum.Infrastructure.TelegramPipeline;

/// <summary>
/// Маршрутизатор: принимает Telegram Update, классифицирует намерение
/// и отправляет нужную команду/запрос через MediatR.
/// 
/// Архитектурная идея: вместо Controller-per-command используется
/// единая точка входа + intent-based dispatch. MediatR здесь — 
/// исполнительный конвейер, а не точка регистрации роутов.
/// </summary>
public sealed class UpdateDispatcher(IMediator mediator)
{
    public async Task<BotReply> DispatchAsync(Update update, CancellationToken ct = default)
    {
        var message = update.Message;
        if (message is null)
            return Fallback();

        var userId = message.From?.Id ?? 0;
        var firstName = message.From?.FirstName;
        var text = message.Text;

        // Deep link parameter для /start qr_XXX
        string? startParam = null;
        if (text?.StartsWith("/start ", StringComparison.Ordinal) is true)
            startParam = text["/start ".Length..].Trim();

        var (intent, payload) = IntentClassifier.Classify(text, startParam);

        return intent switch
        {
            IncomingIntent.WelcomeGreeting =>
                await mediator.Send(new WelcomeVisitorCommand(userId, firstName), ct),
            IncomingIntent.SearchPrompt =>
                new BotReply(
                    "🔍 Напишите название животного для поиска.\n\n" +
                    "Например: *снежный барс*, *беркут*, *архар*",
                    BotReplyKind.Markdown), 
            IncomingIntent.QrScan when payload is not null =>
                await mediator.Send(new ResolveQrCodeCommand(userId, payload), ct),

            IncomingIntent.SpecimenSearch when payload is not null =>
                await mediator.Send(new SearchSpecimenQuery(payload), ct),

            IncomingIntent.ShowFaq =>
                await mediator.Send(new ShowFaqCommand(), ct),

            IncomingIntent.ContactStaff =>
                new BotReply(
                    "📞 Свяжитесь с нами:\n" +
                    "Тел: +996 312 900 243\n" +
                    "Email: zoomuseum@krsu.edu.kg\n\n" +
                    "Сотрудники работают Пн–Пт с 9:00 до 17:00.",
                    BotReplyKind.Markdown),

            IncomingIntent.FreeQuestion when payload is not null =>
                await mediator.Send(new AskFreeQuestionCommand(userId, payload), ct),

            _ => Fallback()
        };
    }

    private static BotReply Fallback() =>
        new("Напишите название животного или задайте вопрос — я помогу! " +
            "Или нажмите /start для главного меню.");
}
