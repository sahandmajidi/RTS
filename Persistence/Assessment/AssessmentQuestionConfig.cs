using Entities.Assessment;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Assessment;

public sealed class AssessmentQuestionConfig : IEntityTypeConfiguration<AssessmentQuestion>
{
    public void Configure(EntityTypeBuilder<AssessmentQuestion> builder)
    {
        builder.Property(item => item.Title).HasMaxLength(600).IsRequired();
        builder.Property(item => item.Prompt).HasMaxLength(1200);
        builder.Property(item => item.Weight).HasPrecision(8, 4);
        builder.HasIndex(item => new { item.AssessmentSectionId, item.IsActive, item.SortOrder });
        builder.HasOne<AssessmentSection>()
            .WithMany()
            .HasForeignKey(item => item.AssessmentSectionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
