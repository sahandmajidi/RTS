using Entities.Common.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Common.Security;

public class AuditLogConfig : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Username).HasMaxLength(100);
        builder.Property(e => e.IpAddress).HasMaxLength(50).IsRequired();
        builder.Property(e => e.UserAgent).HasMaxLength(500);
        builder.Property(e => e.Details).HasMaxLength(1000);

        builder.HasIndex(e => e.Timestamp);
        builder.HasIndex(e => e.Username);
        builder.HasIndex(e => e.EventType);
    }
}
