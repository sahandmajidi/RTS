using Entities.Pricing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Pricing;

public sealed class PriceCalculationConfig : IEntityTypeConfiguration<PriceCalculation>
{
    public void Configure(EntityTypeBuilder<PriceCalculation> builder)
    {
        builder.Property(item => item.TrackingCode).HasMaxLength(24).IsRequired();
        builder.Property(item => item.ProductCodeSnapshot).HasMaxLength(40).IsRequired();
        builder.Property(item => item.ProductTitleSnapshot).HasMaxLength(160).IsRequired();
        builder.Property(item => item.CurrencySnapshot).HasMaxLength(12).IsRequired();
        builder.Property(item => item.LengthMeters).HasPrecision(12, 4);
        builder.Property(item => item.City).HasMaxLength(100);
        builder.Property(item => item.TotalAmount).HasPrecision(20, 2);
        builder.Property(item => item.AmountPerMeter).HasPrecision(20, 2);
        builder.Property(item => item.AmountPerPiece).HasPrecision(20, 2);
        builder.HasIndex(item => item.TrackingCode).IsUnique();
        builder.HasIndex(item => item.CalculatedAtUtc);
        builder.HasMany(item => item.Lines)
            .WithOne(item => item.PriceCalculation)
            .HasForeignKey(item => item.PriceCalculationId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<TircheProduct>()
            .WithMany()
            .HasForeignKey(item => item.TircheProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
