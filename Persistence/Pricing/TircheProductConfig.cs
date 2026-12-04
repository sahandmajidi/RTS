using Entities.Pricing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Pricing;

public sealed class TircheProductConfig : IEntityTypeConfiguration<TircheProduct>
{
    public void Configure(EntityTypeBuilder<TircheProduct> builder)
    {
        builder.Property(item => item.Code).HasMaxLength(40).IsRequired();
        builder.Property(item => item.Title).HasMaxLength(160).IsRequired();
        builder.Property(item => item.Description).HasMaxLength(600);
        builder.Property(item => item.SalesUnit).HasMaxLength(30).IsRequired();
        builder.HasIndex(item => item.Code).IsUnique();
        builder.HasIndex(item => item.IsEnabled);
        builder.HasMany(item => item.RecipeComponents)
            .WithOne(item => item.TircheProduct)
            .HasForeignKey(item => item.TircheProductId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
