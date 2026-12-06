using Entities.Seminars;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Seminars;

public sealed class SeminarSpeakerConfig : IEntityTypeConfiguration<SeminarSpeaker>
{
    public void Configure(EntityTypeBuilder<SeminarSpeaker> builder)
    {
        builder.Property(item => item.Name).HasMaxLength(160).IsRequired();
        builder.Property(item => item.JobTitle).HasMaxLength(180);
        builder.Property(item => item.Bio).HasMaxLength(800);
        builder.HasOne(item => item.PhotoMedia).WithMany().HasForeignKey(item => item.PhotoMediaId).OnDelete(DeleteBehavior.SetNull);
    }
}
