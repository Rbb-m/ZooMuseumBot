using MediatR;
using ZooMuseum.Application.Common;

namespace ZooMuseum.Application.Conversation;

public sealed record ShowFaqCommand : IBotCommand;

public sealed class ShowFaqHandler : IRequestHandler<ShowFaqCommand, BotReply>
{
    private static readonly string FaqText =
        "📋 *Часто задаваемые вопросы*\n\n" +
        "🕐 *Часы работы*\n" +
        "Пн–Пт: 9:00 – 17:00\n" +
        "Сб: 10:00 – 15:00\n" +
        "Вс: выходной\n\n" +
        "🎟 *Стоимость билетов*\n" +
        "Взрослые: 150 сом\n" +
        "Дети (до 12 лет): 80 сом\n" +
        "Студенты: 100 сом\n\n" +
        "📍 *Адрес*\n" +
        "г. Бишкек, ул. Киевская 44 (КРСУ)\n\n" +
        "🌿 *О коллекции*\n" +
        "В музее хранится более 5 000 экспонатов: чучела, скелеты, энтомологические препараты.\n\n" +
        "❓ Не нашли ответ? Задайте вопрос свободно — я отвечу!";

    public Task<BotReply> Handle(ShowFaqCommand cmd, CancellationToken ct) =>
        Task.FromResult(new BotReply(FaqText, BotReplyKind.Markdown));
}
