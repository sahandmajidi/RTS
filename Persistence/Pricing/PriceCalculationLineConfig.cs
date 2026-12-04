using Entities.Pricing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Pricing;

public sealed class PriceCalculationLineConfig : IEntityTypeConfiguration<PriceCalculationLine>
{
    public void Configure(EntityTypeBuilder<PriceCalculationLine> builder)
    {
        builder.Property(item => item.SpecificationCode).HasMaxLength(60).IsRequired();
        builder.Property(item => item.TitleSnapshot).HasMaxLength(160).IsRequired();
        builder.Property(item => item.UnitSnapshot).HasMaxLength(30).IsRequired();
        builder.Property(item => item.CurrencySnapshot).HasMaxLength(12).IsRequired();
        builder.Property(item => item.Quantity).HasPrecision(20, 6);
        builder.Property(item => item.RateAmount).HasPrecision(18, 2);
        builder.Property(item => item.LineAmount).HasPrecision(20, 2);
        builder.HasOne(item => item.PricingRate)
            .WithMany()
            .HasForeignKey(item => item.PricingRateId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
