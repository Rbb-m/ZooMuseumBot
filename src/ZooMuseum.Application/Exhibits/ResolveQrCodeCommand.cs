using MediatR;
using ZooMuseum.Application.Common;

namespace ZooMuseum.Application.Exhibits;

// ── Команда ──────────────────────────────────────────────────────────────────

public sealed record ResolveQrCodeCommand(long TelegramUserId, string QrToken)
    : IBotCommand;

// ── Обработчик ───────────────────────────────────────────────────────────────

public sealed class ResolveQrCodeHandler(
    ISpecimenStore specimens,
    IAiResponder ai)
    : IRequestHandler<ResolveQrCodeCommand, BotReply>
{
    public async Task<BotReply> Handle(ResolveQrCodeCommand cmd, CancellationToken ct)
    {
        var specimen = await specimens.FindByQrTokenAsync(cmd.QrToken, ct);

        if (specimen is null)
            return new BotReply(
                "😕 Экспонат не найден. Возможно, QR-код устарел — обратитесь к сотруднику музея.");

        // Просим AI сформировать увлекательный рассказ об экспонате
        var prompt =
            $"Расскажи интересный и краткий (3–4 предложения) рассказ об этом экспонате для посетителя музея. " +
            $"Данные: {specimen.BuildSummaryForAi()}";

        var story = await ai.GenerateAnswerAsync(
            "Ты — увлекательный рассказчик в зоологическом музее. Пиши живо и доступно.",
            prompt,
            [],
            ct);

        var text =
            $"🦎 *{specimen.Name}*\n" +
            $"_{specimen.LatinName}_\n\n" +
            $"{story}\n\n" +
            $"📍 {(specimen.IsOnDisplay ? "Сейчас в экспозиции" : "В фондохранилище")}\n" +
            $"🗓 Поступил в коллекцию: {specimen.AcquiredYear.Year} г.";

        return new BotReply(text, BotReplyKind.Markdown);
        
    }
}
