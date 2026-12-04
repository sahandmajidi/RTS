using Entities.Pricing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Pricing;

public sealed class ProductRecipeComponentConfig : IEntityTypeConfiguration<ProductRecipeComponent>
{
    public void Configure(EntityTypeBuilder<ProductRecipeComponent> builder)
    {
        builder.Property(item => item.SpecificationCode).HasMaxLength(60).IsRequired();
        builder.Property(item => item.Title).HasMaxLength(160).IsRequired();
        builder.Property(item => item.Unit).HasMaxLength(30).IsRequired();
        builder.Property(item => item.ConsumptionBasis)
            .HasDefaultValue(Entities.Pricing.PricingConsumptionBasis.PerMeter)
            .HasSentinel(Entities.Pricing.PricingConsumptionBasis.PerMeter);
        builder.Property(item => item.QuantityPerMeter).HasPrecision(18, 6);
        builder.Property(item => item.WastePercent).HasPrecision(8, 4);
        builder.HasIndex(item => new { item.TircheProductId, item.SortOrder });
    }
}
