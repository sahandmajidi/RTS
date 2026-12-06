using Entities.Content;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Content;

public sealed class MediaAssetConfig : IEntityTypeConfiguration<MediaAsset>
{
    public void Configure(EntityTypeBuilder<MediaAsset> builder)
    {
        builder.Property(item => item.Title).HasMaxLength(160).IsRequired();
        builder.Property(item => item.AltText).HasMaxLength(240);
        builder.Property(item => item.FileName).HasMaxLength(260).IsRequired();
        builder.Property(item => item.Url).HasMaxLength(500).IsRequired();
        builder.Property(item => item.ContentType).HasMaxLength(80).IsRequired();
        builder.HasIndex(item => item.FileName).IsUnique();
        builder.HasIndex(item => item.UploadedAtUtc);
    }
}
