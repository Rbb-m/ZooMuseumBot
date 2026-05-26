
using Microsoft.EntityFrameworkCore;
using ZooMuseum.Domain.Entities;

namespace ZooMuseum.Infrastructure.Persistence.Ef;

public sealed class MuseumDbContext(DbContextOptions<MuseumDbContext> options)
    : DbContext(options)
{
    public DbSet<SpecimenRecord> Specimens => Set<SpecimenRecord>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<SpecimenRecord>(e =>
        {
            e.ToTable("specimens");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.QrToken).HasColumnName("qr_token").IsRequired();
            e.Property(x => x.Name).HasColumnName("name").IsRequired();
            e.Property(x => x.LatinName).HasColumnName("latin_name").IsRequired();
            e.Property(x => x.Category).HasColumnName("category").IsRequired();
            e.Property(x => x.ShortDescription).HasColumnName("short_description").IsRequired();
            e.Property(x => x.FullDescription).HasColumnName("full_description").IsRequired();
            e.Property(x => x.InterestingFacts).HasColumnName("interesting_facts");
            e.Property(x => x.ConservationStatus).HasColumnName("conservation_status");
            e.Property(x => x.Habitat).HasColumnName("habitat").IsRequired();
            e.Property(x => x.Diet).HasColumnName("diet");
            e.Property(x => x.Behavior).HasColumnName("behavior");
            e.Property(x => x.Reproduction).HasColumnName("reproduction");
            e.Property(x => x.BodySize).HasColumnName("body_size");
            e.Property(x => x.StorageLocation).HasColumnName("storage_location").IsRequired();
            e.Property(x => x.SpecimenType).HasColumnName("specimen_type");
            e.Property(x => x.AcquisitionSource).HasColumnName("acquisition_source");
            e.Property(x => x.IsOnDisplay).HasColumnName("is_on_display");
            e.Property(x => x.AcquiredYear).HasColumnName("acquired_year");
            e.Property(x => x.KyrgyzstanConnection).HasColumnName("kyrgyzstan_connection");
            e.Property(x => x.RedBookStatus).HasColumnName("red_book_status");
            e.HasIndex(x => x.QrToken).IsUnique();
        });
    }
}