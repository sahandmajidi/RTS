using Entities.Assessment;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Assessment;

public sealed class AssessmentSectionConfig : IEntityTypeConfiguration<AssessmentSection>
{
    public void Configure(EntityTypeBuilder<AssessmentSection> builder)
    {
        builder.Property(item => item.Code).HasMaxLength(60).IsRequired();
        builder.Property(item => item.Title).HasMaxLength(160).IsRequired();
        builder.Property(item => item.Description).HasMaxLength(600);
        builder.Property(item => item.Weight).HasPrecision(8, 4);
        builder.HasIndex(item => new { item.AssessmentTemplateId, item.Code }).IsUnique();
        builder.HasIndex(item => new { item.AssessmentTemplateId, item.IsActive, item.SortOrder });
        builder.HasOne<AssessmentTemplate>()
            .WithMany()
            .HasForeignKey(item => item.AssessmentTemplateId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
