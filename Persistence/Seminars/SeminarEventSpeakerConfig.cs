using Entities.Seminars;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Seminars;

public sealed class SeminarEventSpeakerConfig : IEntityTypeConfiguration<SeminarEventSpeaker>
{
    public void Configure(EntityTypeBuilder<SeminarEventSpeaker> builder)
    {
        builder.HasIndex(item => new { item.SeminarEventId, item.SeminarSpeakerId }).IsUnique();
        builder.HasIndex(item => new { item.SeminarEventId, item.SortOrder });
        builder.HasOne(item => item.SeminarEvent).WithMany(item => item.Speakers).HasForeignKey(item => item.SeminarEventId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(item => item.SeminarSpeaker).WithMany().HasForeignKey(item => item.SeminarSpeakerId).OnDelete(DeleteBehavior.Restrict);
    }
}
