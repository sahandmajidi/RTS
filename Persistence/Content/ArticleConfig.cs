using Entities.Content;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Content;

public sealed class ArticleConfig : IEntityTypeConfiguration<Article>
{
    public void Configure(EntityTypeBuilder<Article> builder)
    {
        builder.Property(item => item.Title).HasMaxLength(180).IsRequired();
        builder.Property(item => item.Slug).HasMaxLength(180).IsRequired();
        builder.Property(item => item.Excerpt).HasMaxLength(800).IsRequired();
        builder.Property(item => item.Body).HasColumnType("text").IsRequired();
        builder.Property(item => item.AuthorName).HasMaxLength(120);
        builder.Property(item => item.SeoTitle).HasMaxLength(180);
        builder.Property(item => item.SeoDescription).HasMaxLength(320);
        builder.HasIndex(item => item.Slug).IsUnique();
        builder.HasIndex(item => new { item.IsPublished, item.PublishedAtUtc });
        builder.HasIndex(item => item.UpdatedAtUtc);
        builder.HasOne(item => item.Category).WithMany().HasForeignKey(item => item.CategoryId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(item => item.FeaturedMedia).WithMany().HasForeignKey(item => item.FeaturedMediaId).OnDelete(DeleteBehavior.SetNull);
    }
}
