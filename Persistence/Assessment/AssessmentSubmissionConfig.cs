using Entities.Assessment;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Assessment;

public sealed class AssessmentSubmissionConfig : IEntityTypeConfiguration<AssessmentSubmission>
{
    public void Configure(EntityTypeBuilder<AssessmentSubmission> builder)
    {
        builder.Property(item => item.TrackingCode).HasMaxLength(24).IsRequired();
        builder.Property(item => item.TemplateTitleSnapshot).HasMaxLength(160).IsRequired();
        builder.Property(item => item.ContactName).HasMaxLength(160).IsRequired();
        builder.Property(item => item.Phone).HasMaxLength(30).IsRequired();
        builder.Property(item => item.FactoryName).HasMaxLength(160).IsRequired();
        builder.Property(item => item.City).HasMaxLength(100).IsRequired();
        builder.Property(item => item.BusinessType).HasMaxLength(160);
        builder.Property(item => item.MonthlyCapacity).HasPrecision(18, 2);
        builder.Property(item => item.OverallScore).HasPrecision(8, 4);
        builder.Property(item => item.OverallPercent).HasPrecision(5, 2);
        builder.Property(item => item.ResultTitle).HasMaxLength(120).IsRequired();
        builder.HasIndex(item => item.TrackingCode).IsUnique();
        builder.HasIndex(item => item.SubmittedAtUtc);
        builder.HasOne<AssessmentTemplate>()
            .WithMany()
            .HasForeignKey(item => item.AssessmentTemplateId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
