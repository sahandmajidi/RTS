using Entities.Seminars;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Seminars;

public sealed class SeminarRegistrationConfig : IEntityTypeConfiguration<SeminarRegistration>
{
    public void Configure(EntityTypeBuilder<SeminarRegistration> builder)
    {
        builder.Property(item => item.TrackingCode).HasMaxLength(24).IsRequired();
        builder.Property(item => item.ContactName).HasMaxLength(160).IsRequired();
        builder.Property(item => item.Phone).HasMaxLength(30).IsRequired();
        builder.Property(item => item.NormalizedPhone).HasMaxLength(30).IsRequired();
        builder.Property(item => item.City).HasMaxLength(100);
        builder.Property(item => item.Company).HasMaxLength(160);
        builder.Property(item => item.JobTitle).HasMaxLength(120);
        builder.Property(item => item.Notes).HasMaxLength(1000);
        builder.Property(item => item.Status).HasConversion<int>();
        builder.HasIndex(item => item.TrackingCode).IsUnique();
        builder.HasIndex(item => new { item.SeminarEventId, item.NormalizedPhone }).IsUnique();
        builder.HasIndex(item => new { item.SeminarEventId, item.Status, item.CreatedAtUtc });
        builder.HasIndex(item => item.CreatedAtUtc);
        builder.HasOne(item => item.SeminarEvent).WithMany().HasForeignKey(item => item.SeminarEventId).OnDelete(DeleteBehavior.Restrict);
    }
}
