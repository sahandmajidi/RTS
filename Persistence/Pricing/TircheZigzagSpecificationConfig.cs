using Entities.Pricing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Pricing;

public sealed class TircheZigzagSpecificationConfig : IEntityTypeConfiguration<TircheZigzagSpecification>
{
    public void Configure(EntityTypeBuilder<TircheZigzagSpecification> builder)
    {
        builder.Property(item => item.Code).HasMaxLength(60).IsRequired();
        builder.Property(item => item.Title).HasMaxLength(160).IsRequired();
        builder.Property(item => item.KilogramsPerTirche).HasPrecision(18, 6);
        builder.HasIndex(item => item.Code).IsUnique();
        builder.HasIndex(item => new { item.IsEnabled, item.Code });
    }
}
