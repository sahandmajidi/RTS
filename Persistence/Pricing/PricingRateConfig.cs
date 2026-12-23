using Entities.Pricing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Pricing;

public sealed class PricingRateConfig : IEntityTypeConfiguration<PricingRate>
{
    public void Configure(EntityTypeBuilder<PricingRate> builder)
    {
        builder.Property(item => item.SpecificationCode).HasMaxLength(60).IsRequired();
        builder.Property(item => item.Title).HasMaxLength(160).IsRequired();
        builder.Property(item => item.Unit).HasMaxLength(30).IsRequired();
        builder.Property(item => item.Currency).HasMaxLength(12).IsRequired();
        builder.Property(item => item.Amount).HasPrecision(18, 2);
        builder.Property(item => item.KilogramsPerMeter).HasPrecision(18, 6);
        builder.Property(item => item.City).HasMaxLength(100).HasDefaultValue(string.Empty);
        builder.Property(item => item.ValidFrom).HasColumnType("date");
        builder.Property(item => item.ValidUntil).HasColumnType("date");
        builder.Property(item => item.Source).HasMaxLength(160);
        builder.Property(item => item.Notes).HasMaxLength(1000);
        builder.Property(item => item.RecordedBy).HasMaxLength(120);
        builder.HasIndex(item => new { item.Kind, item.SpecificationCode, item.City, item.ValidFrom });
        builder.HasIndex(item => new { item.Kind, item.SpecificationCode, item.City, item.VersionNumber }).IsUnique();
        builder.HasIndex(item => item.CreatedAtUtc);
    }
}
