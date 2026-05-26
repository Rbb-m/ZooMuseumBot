using MediatR;
using ZooMuseum.Application.Common;
using ZooMuseum.Domain.Entities;

namespace ZooMuseum.Application.Exhibits;

// ── Запрос ───────────────────────────────────────────────────────────────────

public sealed record SearchSpecimenQuery(string Keyword)
    : IBotQuery<BotReply>;

// ── Обработчик ───────────────────────────────────────────────────────────────

public sealed class SearchSpecimenHandler(ISpecimenStore specimens)
    : IRequestHandler<SearchSpecimenQuery, BotReply>
{
    public async Task<BotReply> Handle(SearchSpecimenQuery query, CancellationToken ct)
    {
        var results = await specimens.SearchByKeywordAsync(query.Keyword, ct);

        if (results.Count == 0)
            return new BotReply(
                $"🔍 По запросу *\"{query.Keyword}\"* ничего не найдено.\n\n" +
                "Попробуйте другое название или задайте вопрос свободно.",
                BotReplyKind.Markdown);

        if (results.Count == 1)
            return FormatSingleSpecimen(results[0]);

        return FormatSpecimenList(results, query.Keyword);
    }

    private static BotReply FormatSingleSpecimen(Specimen s)
    {
        var text =
            $"🦎 *{s.Name}* ({s.LatinName})\n" +
            $"Категория: {s.Category}\n" +
            $"Среда обитания: {s.Habitat}\n\n" +
            $"{s.ShortDescription}\n\n" +
            $"📍 {(s.IsOnDisplay ? "В экспозиции" : "В фондохранилище")}";

        return new BotReply(text, BotReplyKind.Markdown);
    }

    private static BotReply FormatSpecimenList(IReadOnlyList<Specimen> list, string keyword)
    {
        var lines = list.Take(8).Select((s, i) =>
            $"{i + 1}. *{s.Name}* — {s.Category}");

        var text =
            $"🔍 По запросу *\"{keyword}\"* найдено {list.Count} экспонат(ов):\n\n" +
            string.Join("\n", lines) + "\n\n" +
            "Уточните название для получения подробной информации.";

        return new BotReply(text, BotReplyKind.Markdown);
    }
}
