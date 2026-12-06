using Entities.Content;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Content;

public sealed class GalleryItemConfig : IEntityTypeConfiguration<GalleryItem>
{
    public void Configure(EntityTypeBuilder<GalleryItem> builder)
    {
        builder.Property(item => item.Title).HasMaxLength(180).IsRequired();
        builder.Property(item => item.Caption).HasMaxLength(800);
        builder.HasIndex(item => new { item.IsPublished, item.SortOrder });
        builder.HasOne(item => item.Category).WithMany().HasForeignKey(item => item.CategoryId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(item => item.MediaAsset).WithMany().HasForeignKey(item => item.MediaAssetId).OnDelete(DeleteBehavior.Restrict);
    }
}
