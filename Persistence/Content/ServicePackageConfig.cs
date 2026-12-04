using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Content;

public sealed class ServicePackageConfig : IEntityTypeConfiguration<ServicePackage>
{
    public void Configure(EntityTypeBuilder<ServicePackage> builder)
    {
        builder.Property(item => item.Slug).HasMaxLength(100).IsRequired();
        builder.Property(item => item.Title).HasMaxLength(160).IsRequired();
        builder.Property(item => item.Eyebrow).HasMaxLength(120);
        builder.Property(item => item.Icon).HasMaxLength(20);
        builder.Property(item => item.Summary).HasMaxLength(600).IsRequired();
        builder.Property(item => item.Description).HasColumnType("text").IsRequired();
        builder.Property(item => item.Duration).HasMaxLength(120);
        builder.Property(item => item.Highlights).HasColumnType("text");
        builder.Property(item => item.CallToAction).HasMaxLength(100);
        builder.Property(item => item.SeoTitle).HasMaxLength(160);
        builder.Property(item => item.SeoDescription).HasMaxLength(320);
        builder.Property(item => item.SeoCanonicalUrl).HasMaxLength(500);
        builder.HasIndex(item => item.Slug).IsUnique();
        builder.HasIndex(item => new { item.IsPublished, item.SortOrder });
    }
}
