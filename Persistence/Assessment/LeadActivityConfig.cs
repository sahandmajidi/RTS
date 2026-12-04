using Entities.Assessment;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Assessment;

public sealed class LeadActivityConfig : IEntityTypeConfiguration<LeadActivity>
{
    public void Configure(EntityTypeBuilder<LeadActivity> builder)
    {
        builder.Property(item => item.Description).HasMaxLength(1000).IsRequired();
        builder.Property(item => item.PerformedBy).HasMaxLength(120);
        builder.HasIndex(item => new { item.LeadId, item.CreatedAtUtc });
        builder.HasIndex(item => new { item.IsCompleted, item.DueAtUtc });
        builder.HasOne<Lead>()
            .WithMany()
            .HasForeignKey(item => item.LeadId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
