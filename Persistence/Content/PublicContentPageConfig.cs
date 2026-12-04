using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Content;

public sealed class PublicContentPageConfig : IEntityTypeConfiguration<PublicContentPage>
{
    public void Configure(EntityTypeBuilder<PublicContentPage> builder)
    {
        builder.Property(item => item.Slug).HasMaxLength(80).IsRequired();
        builder.Property(item => item.Title).HasMaxLength(160).IsRequired();
        builder.Property(item => item.Heading).HasMaxLength(240).IsRequired();
        builder.Property(item => item.Summary).HasMaxLength(1000).IsRequired();
        builder.Property(item => item.Body).HasColumnType("text");
        builder.Property(item => item.Highlights).HasColumnType("text");
        builder.Property(item => item.SeoTitle).HasMaxLength(160);
        builder.Property(item => item.SeoDescription).HasMaxLength(320);
        builder.Property(item => item.SeoCanonicalUrl).HasMaxLength(500);
        builder.HasIndex(item => item.Slug).IsUnique();
    }
}
