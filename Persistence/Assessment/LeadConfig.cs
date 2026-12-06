using Entities.Assessment;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Assessment;

public sealed class LeadConfig : IEntityTypeConfiguration<Lead>
{
    public void Configure(EntityTypeBuilder<Lead> builder)
    {
        builder.Property(item => item.ContactName).HasMaxLength(160).IsRequired();
        builder.Property(item => item.Phone).HasMaxLength(30).IsRequired();
        builder.Property(item => item.Company).HasMaxLength(160);
        builder.Property(item => item.City).HasMaxLength(100);
        builder.Property(item => item.RequestType)
            .HasDefaultValue(LeadRequestType.Assessment)
            .HasSentinel(LeadRequestType.Assessment);
        builder.Property(item => item.JobTitle).HasMaxLength(120);
        builder.Property(item => item.Message).HasMaxLength(2000);
        builder.Property(item => item.Source).HasMaxLength(60).IsRequired();
        builder.HasIndex(item => item.AssessmentSubmissionId).IsUnique();
        builder.HasIndex(item => new { item.Status, item.CreatedAtUtc });
        builder.HasIndex(item => item.CreatedAtUtc);
        builder.HasOne<AssessmentSubmission>()
            .WithMany()
            .HasForeignKey(item => item.AssessmentSubmissionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
