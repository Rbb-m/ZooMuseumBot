using Microsoft.EntityFrameworkCore;
using ZooMuseum.Application.Common;
using ZooMuseum.Domain.Entities;

namespace ZooMuseum.Infrastructure.Persistence.Ef;

internal sealed class PostgresSpecimenStore(MuseumDbContext db) : ISpecimenStore
{
    public async Task<Specimen?> FindByQrTokenAsync(string token, CancellationToken ct = default)
    {
        var record = await db.Specimens
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.QrToken == token, ct);

        return record is null ? null : MapToDomain(record);
    }

    public async Task<IReadOnlyList<Specimen>> SearchByKeywordAsync(
        string keyword, CancellationToken ct = default)
    {
        var lower = keyword.ToLower();

        var records = await db.Specimens
            .AsNoTracking()
            .Where(s =>
                EF.Functions.ILike(s.Name, $"%{lower}%") ||
                EF.Functions.ILike(s.LatinName, $"%{lower}%") ||
                EF.Functions.ILike(s.Category, $"%{lower}%") ||
                EF.Functions.ILike(s.ShortDescription, $"%{lower}%"))
            .ToListAsync(ct);

        return records.Select(MapToDomain).ToList();
    }

    public async Task<IReadOnlyList<Specimen>> ListOnDisplayAsync(CancellationToken ct = default)
    {
        var records = await db.Specimens
            .AsNoTracking()
            .Where(s => s.IsOnDisplay)
            .ToListAsync(ct);

        return records.Select(MapToDomain).ToList();
    }

  private static Specimen MapToDomain(SpecimenRecord r) =>
    Specimen.Create(
        qrToken: r.QrToken,
        name: r.Name,
        latinName: r.LatinName,
        category: r.Category,
        shortDescription: r.ShortDescription,
        fullDescription: r.FullDescription,
        interestingFacts: r.InterestingFacts,
        conservationStatus: r.ConservationStatus,
        habitat: r.Habitat,
        diet: r.Diet,
        behavior: r.Behavior,
        reproduction: r.Reproduction,
        bodySize: r.BodySize,
        storageLocation: r.StorageLocation,
        specimenType: r.SpecimenType,
        acquisitionSource: r.AcquisitionSource,
        isOnDisplay: r.IsOnDisplay,
        acquiredYear: r.AcquiredYear,
        kyrgyzstanConnection: r.KyrgyzstanConnection,
        redBookStatus: r.RedBookStatus);
}