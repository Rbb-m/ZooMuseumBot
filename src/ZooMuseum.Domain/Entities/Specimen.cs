namespace ZooMuseum.Domain.Entities;

public sealed class Specimen
{
    public Guid Id { get; private init; } = Guid.NewGuid();
    public string QrToken { get; private init; } = default!;
    public string Name { get; private init; } = default!;
    public string LatinName { get; private init; } = default!;
    public string Category { get; private init; } = default!;
    public string ShortDescription { get; private init; } = default!;
    public string FullDescription { get; private init; } = default!;
    public string InterestingFacts { get; private init; } = default!;
    public string ConservationStatus { get; private init; } = default!;
    public string Habitat { get; private init; } = default!;
    public string Diet { get; private init; } = default!;
    public string Behavior { get; private init; } = default!;
    public string Reproduction { get; private init; } = default!;
    public string BodySize { get; private init; } = default!;
    public string StorageLocation { get; private init; } = default!;
    public string SpecimenType { get; private init; } = default!;
    public string AcquisitionSource { get; private init; } = default!;
    public bool IsOnDisplay { get; private init; }
    public DateOnly AcquiredYear { get; private init; }
    public string KyrgyzstanConnection { get; private init; } = default!;
    public string RedBookStatus { get; private init; } = default!;

    // Короткая версия для seed-данных и in-memory хранилища
    public static Specimen Create(
        string qrToken,
        string name,
        string latinName,
        string category,
        string description,
        string habitat,
        string storageLocation,
        bool isOnDisplay,
        DateOnly acquiredYear) => new()
    {
        QrToken = qrToken,
        Name = name,
        LatinName = latinName,
        Category = category,
        ShortDescription = description,
        FullDescription = description,      // дублируем пока нет отдельных данных
        InterestingFacts = string.Empty,
        ConservationStatus = string.Empty,
        Habitat = habitat,
        Diet = string.Empty,
        Behavior = string.Empty,
        Reproduction = string.Empty,
        BodySize = string.Empty,
        StorageLocation = storageLocation,
        SpecimenType = string.Empty,
        AcquisitionSource = string.Empty,
        IsOnDisplay = isOnDisplay,
        AcquiredYear = acquiredYear,
        KyrgyzstanConnection = string.Empty,
        RedBookStatus = string.Empty
    };// Полная версия для PostgreSQL
public static Specimen Create(
    string qrToken,
    string name,
    string latinName,
    string category,
    string shortDescription,
    string fullDescription,
    string interestingFacts,
    string conservationStatus,
    string habitat,
    string diet,
    string behavior,
    string reproduction,
    string bodySize,
    string storageLocation,
    string specimenType,
    string acquisitionSource,
    bool isOnDisplay,
    DateOnly acquiredYear,
    string kyrgyzstanConnection,
    string redBookStatus) => new()
{
    QrToken = qrToken,
    Name = name,
    LatinName = latinName,
    Category = category,
    ShortDescription = shortDescription,
    FullDescription = fullDescription,
    InterestingFacts = interestingFacts,
    ConservationStatus = conservationStatus,
    Habitat = habitat,
    Diet = diet,
    Behavior = behavior,
    Reproduction = reproduction,
    BodySize = bodySize,
    StorageLocation = storageLocation,
    SpecimenType = specimenType,
    AcquisitionSource = acquisitionSource,
    IsOnDisplay = isOnDisplay,
    AcquiredYear = acquiredYear,
    KyrgyzstanConnection = kyrgyzstanConnection,
    RedBookStatus = redBookStatus
};

    // Полный контекст для AI — чем больше данных тем лучше ответ
    public string BuildAiContext() =>
        $"""
        Экспонат: {Name} ({LatinName})
        Категория: {Category}
        Тип экспоната: {SpecimenType}
        Статус охраны: {ConservationStatus}
        Красная книга: {RedBookStatus}
        
        Описание: {FullDescription}
        
        Биология:
        - Среда обитания: {Habitat}
        - Питание: {Diet}
        - Поведение: {Behavior}
        - Размножение: {Reproduction}
        - Размеры: {BodySize}
        
        Интересные факты: {InterestingFacts}
        
        Связь с Кыргызстаном: {KyrgyzstanConnection}
        
        В музее: {(IsOnDisplay ? "В экспозиции" : "В фондохранилище")}
        Местонахождение: {StorageLocation}
        Поступил: {AcquiredYear.Year} г. от {AcquisitionSource}
        """;
    public string BuildSummaryForAi() =>
        $"Экспонат: {Name} ({LatinName}). " +
        $"Категория: {Category}. " +
        $"Среда обитания: {Habitat}. " +
        $"{ShortDescription}";
}