using Entities.Administration;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Administration;

public sealed class AdminOperationAuditConfig : IEntityTypeConfiguration<AdminOperationAudit>
{
    public void Configure(EntityTypeBuilder<AdminOperationAudit> builder)
    {
        builder.Property(item => item.ActorName).HasMaxLength(120).IsRequired();
        builder.Property(item => item.PagePath).HasMaxLength(240).IsRequired();
        builder.Property(item => item.HandlerName).HasMaxLength(100).IsRequired();
        builder.Property(item => item.HttpMethod).HasMaxLength(10).IsRequired();
        builder.Property(item => item.Outcome).HasMaxLength(40).IsRequired();
        builder.Property(item => item.TargetReference).HasMaxLength(160);
        builder.Property(item => item.IpAddress).HasMaxLength(45).IsRequired();
        builder.HasIndex(item => item.OccurredAtUtc);
        builder.HasIndex(item => new { item.ActorUserId, item.OccurredAtUtc });
    }
}
