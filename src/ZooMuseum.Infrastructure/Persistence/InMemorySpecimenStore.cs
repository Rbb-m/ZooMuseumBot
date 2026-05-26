using ZooMuseum.Application.Common;
using ZooMuseum.Domain.Entities;

namespace ZooMuseum.Infrastructure.Persistence;

/// <summary>
/// Временное in-memory хранилище для первого этапа разработки.
/// На следующем этапе будет заменено на EF Core + PostgreSQL.
/// </summary>
internal sealed class InMemorySpecimenStore : ISpecimenStore
{
    private static readonly List<Specimen> _catalog = BuildSeedCatalog();

    public Task<Specimen?> FindByQrTokenAsync(string token, CancellationToken ct = default)
    {
        var result = _catalog.FirstOrDefault(s =>
            s.QrToken.Equals(token, StringComparison.OrdinalIgnoreCase));
        return Task.FromResult(result);
    }

    public Task<IReadOnlyList<Specimen>> SearchByKeywordAsync(string keyword, CancellationToken ct = default)
    {
        var lower = keyword.ToLowerInvariant();
        var found = _catalog
            .Where(s =>
                s.Name.Contains(lower, StringComparison.OrdinalIgnoreCase) ||
                s.LatinName.Contains(lower, StringComparison.OrdinalIgnoreCase) ||
                s.Category.Contains(lower, StringComparison.OrdinalIgnoreCase) ||
                s.ShortDescription.Contains(lower, StringComparison.OrdinalIgnoreCase))
            .ToList();

        return Task.FromResult<IReadOnlyList<Specimen>>(found);
    }

    public Task<IReadOnlyList<Specimen>> ListOnDisplayAsync(CancellationToken ct = default)
    {
        var displayed = _catalog.Where(s => s.IsOnDisplay).ToList();
        return Task.FromResult<IReadOnlyList<Specimen>>(displayed);
    }

    private static List<Specimen> BuildSeedCatalog() =>
    [
        Specimen.Create(
            qrToken: "snow-leopard-001",
            name: "Снежный барс",
            latinName: "Panthera uncia",
            category: "Млекопитающие",
            description: "Редкий хищник высокогорий Центральной Азии. Символ КыргызстанаЭкспонат получен в 1987 году от природоохранного фонда.",
            habitat: "Высокогорья Тянь-Шаня и Памира (2000–5000 м)",
            storageLocation: "Зал 1, витрина 3",
            isOnDisplay: true,
            acquiredYear: new DateOnly(1987, 1, 1)),

        Specimen.Create(
            qrToken: "golden-eagle-002",
            name: "Беркут",
            latinName: "Aquila chrysaetos",
            category: "Птицы",
            description: "Крупнейший орёл Евразии. В Кыргызстане традиционно используется для " +
                         "соколиной охоты (беркутчилик). Размах крыльев до 2,2 м.",
            habitat: "Горные долины, степи, лесостепи",
            storageLocation: "Зал 2, витрина 1",
            isOnDisplay: true,
            acquiredYear: new DateOnly(1995, 1, 1)),

        Specimen.Create(
            qrToken: "marco-polo-sheep-003",
            name: "Архар (баран Марко Поло)",
            latinName: "Ovis ammon polii",
            category: "Млекопитающие",
            description: "Горный баран с длиннейшими рогами среди диких овец мира. " +
                         "Занесён в Красную книгу. Рога могут достигать 190 см в длину.",
            habitat: "Памир, высокогорные плато (3500–5500 м)",
            storageLocation: "Зал 1, витрина 5",
            isOnDisplay: true,
            acquiredYear: new DateOnly(2002, 1, 1)),

        Specimen.Create(
            qrToken: "steppe-eagle-004",
            name: "Степной орёл",
            latinName: "Aquila nipalensis",
            category: "Птицы",
            description: "Перелётная хищная птица. Гнездится в степях Кыргызстана. " +
                         "Численность сокращается из-за распашки степей.",
            habitat: "Степи и полупустыни Чуйской долины",
            storageLocation: "Фондохранилище Б-12",
            isOnDisplay: false,
            acquiredYear: new DateOnly(2010, 1, 1)),

        Specimen.Create(
            qrToken: "siberian-ibex-005",
            name: "Сибирский горный козёл (теке)",
            latinName: "Capra sibirica",
            category: "Млекопитающие",
            description: "Один из символов дикой природы Кыргызстана. " +
                         "Самцы имеют характерные загнутые рога длиной до 1 м. " +
                         "Превосходно лазает по скалам.",
            habitat: "Скалистые горы Тянь-Шаня (до 5000 м)",
            storageLocation: "Зал 1, витрина 8",
            isOnDisplay: true,
            acquiredYear: new DateOnly(1998, 1, 1)),
    ];
}
