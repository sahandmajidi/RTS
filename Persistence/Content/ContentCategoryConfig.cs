using Entities.Content;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Content;

public sealed class ContentCategoryConfig : IEntityTypeConfiguration<ContentCategory>
{
    public void Configure(EntityTypeBuilder<ContentCategory> builder)
    {
        builder.Property(item => item.Kind).HasConversion<int>();
        builder.Property(item => item.Name).HasMaxLength(120).IsRequired();
        builder.Property(item => item.Slug).HasMaxLength(120).IsRequired();
        builder.Property(item => item.Description).HasMaxLength(500);
        builder.HasIndex(item => new { item.Kind, item.Slug }).IsUnique();
        builder.HasIndex(item => new { item.Kind, item.IsActive, item.SortOrder });
    }
}
