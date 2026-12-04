using Entities.Assessment;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Assessment;

public sealed class AssessmentAnswerConfig : IEntityTypeConfiguration<AssessmentAnswer>
{
    public void Configure(EntityTypeBuilder<AssessmentAnswer> builder)
    {
        builder.Property(item => item.QuestionTitleSnapshot).HasMaxLength(600).IsRequired();
        builder.Property(item => item.SectionTitleSnapshot).HasMaxLength(160).IsRequired();
        builder.Property(item => item.OptionTitleSnapshot).HasMaxLength(160).IsRequired();
        builder.Property(item => item.Score).HasPrecision(8, 4);
        builder.Property(item => item.QuestionWeight).HasPrecision(8, 4);
        builder.HasIndex(item => new { item.AssessmentSubmissionId, item.AssessmentQuestionId }).IsUnique();
        builder.HasOne<AssessmentSubmission>()
            .WithMany()
            .HasForeignKey(item => item.AssessmentSubmissionId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<AssessmentQuestion>()
            .WithMany()
            .HasForeignKey(item => item.AssessmentQuestionId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<AssessmentOption>()
            .WithMany()
            .HasForeignKey(item => item.AssessmentOptionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
