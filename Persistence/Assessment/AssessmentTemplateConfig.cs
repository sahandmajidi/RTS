using Entities.Assessment;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Assessment;

public sealed class AssessmentTemplateConfig : IEntityTypeConfiguration<AssessmentTemplate>
{
    public void Configure(EntityTypeBuilder<AssessmentTemplate> builder)
    {
        builder.Property(item => item.Code).HasMaxLength(60).IsRequired();
        builder.Property(item => item.Title).HasMaxLength(160).IsRequired();
        builder.Property(item => item.Introduction).HasMaxLength(1000);
        builder.Property(item => item.NeedsAttentionBelowPercent).HasPrecision(5, 2);
        builder.Property(item => item.ReadyToGrowAtPercent).HasPrecision(5, 2);
        builder.HasIndex(item => item.Code).IsUnique();
        builder.HasIndex(item => item.IsPublished);
    }
}
