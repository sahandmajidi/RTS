using Entities.Assessment;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Assessment;

public sealed class AssessmentOptionConfig : IEntityTypeConfiguration<AssessmentOption>
{
    public void Configure(EntityTypeBuilder<AssessmentOption> builder)
    {
        builder.Property(item => item.Title).HasMaxLength(160).IsRequired();
        builder.HasIndex(item => new { item.AssessmentQuestionId, item.SortOrder });
        builder.HasOne<AssessmentQuestion>()
            .WithMany()
            .HasForeignKey(item => item.AssessmentQuestionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
