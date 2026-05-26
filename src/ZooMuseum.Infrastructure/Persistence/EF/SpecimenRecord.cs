namespace ZooMuseum.Infrastructure.Persistence.Ef;

public sealed class SpecimenRecord
{
    public Guid Id { get; set; }
    public string QrToken { get; set; } = string.Empty;

    // Основная информация
    public string Name { get; set; } = string.Empty;
    public string LatinName { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;

    // Подробное описание (для AI)
    public string ShortDescription { get; set; } = string.Empty;
    public string FullDescription { get; set; } = string.Empty;
    public string InterestingFacts { get; set; } = string.Empty;
    public string ConservationStatus { get; set; } = string.Empty;

    // Биология
    public string Habitat { get; set; } = string.Empty;
    public string Diet { get; set; } = string.Empty;
    public string Behavior { get; set; } = string.Empty;
    public string Reproduction { get; set; } = string.Empty;
    public string BodySize { get; set; } = string.Empty;

    // Музейная информация
    public string StorageLocation { get; set; } = string.Empty;
    public string SpecimenType { get; set; } = string.Empty;
    public string AcquisitionSource { get; set; } = string.Empty;
    public bool IsOnDisplay { get; set; }
    public DateOnly AcquiredYear { get; set; }

    // Связь с Кыргызстаном
    public string KyrgyzstanConnection { get; set; } = string.Empty;
    public string RedBookStatus { get; set; } = string.Empty;
}