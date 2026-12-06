using Entities.Seminars;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Seminars;

public sealed class SeminarEventConfig : IEntityTypeConfiguration<SeminarEvent>
{
    public void Configure(EntityTypeBuilder<SeminarEvent> builder)
    {
        builder.Property(item => item.Title).HasMaxLength(180).IsRequired();
        builder.Property(item => item.Slug).HasMaxLength(180).IsRequired();
        builder.Property(item => item.Summary).HasMaxLength(800).IsRequired();
        builder.Property(item => item.Description).HasColumnType("text").IsRequired();
        builder.Property(item => item.Venue).HasMaxLength(180);
        builder.Property(item => item.City).HasMaxLength(100);
        builder.Property(item => item.Status).HasConversion<int>();
        builder.Property(item => item.SeoTitle).HasMaxLength(180);
        builder.Property(item => item.SeoDescription).HasMaxLength(320);
        builder.HasIndex(item => item.Slug).IsUnique();
        builder.HasIndex(item => new { item.Status, item.StartsAtUtc });
        builder.HasOne(item => item.PosterMedia).WithMany().HasForeignKey(item => item.PosterMediaId).OnDelete(DeleteBehavior.SetNull);
    }
}
