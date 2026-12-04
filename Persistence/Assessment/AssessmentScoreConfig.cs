using Entities.Assessment;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Assessment;

public sealed class AssessmentScoreConfig : IEntityTypeConfiguration<AssessmentScore>
{
    public void Configure(EntityTypeBuilder<AssessmentScore> builder)
    {
        builder.Property(item => item.SectionTitleSnapshot).HasMaxLength(160).IsRequired();
        builder.Property(item => item.ScoreAverage).HasPrecision(8, 4);
        builder.Property(item => item.Percent).HasPrecision(5, 2);
        builder.Property(item => item.SectionWeight).HasPrecision(8, 4);
        builder.HasIndex(item => new { item.AssessmentSubmissionId, item.AssessmentSectionId }).IsUnique();
        builder.HasOne<AssessmentSubmission>()
            .WithMany()
            .HasForeignKey(item => item.AssessmentSubmissionId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<AssessmentSection>()
            .WithMany()
            .HasForeignKey(item => item.AssessmentSectionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
