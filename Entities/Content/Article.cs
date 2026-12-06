using System.ComponentModel.DataAnnotations;
using Entities.Common;

namespace Entities.Content;

public sealed class Article : IEntity
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public int? FeaturedMediaId { get; set; }

    [Required, StringLength(180)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(180), RegularExpression("^[a-z0-9]+(?:-[a-z0-9]+)*$")]
    public string Slug { get; set; } = string.Empty;

    [Required, StringLength(800)]
    public string Excerpt { get; set; } = string.Empty;

    [Required]
    public string Body { get; set; } = string.Empty;

    [StringLength(120)]
    public string AuthorName { get; set; } = "جمال رحیمی‌پور";

    [StringLength(180)]
    public string SeoTitle { get; set; } = string.Empty;

    [StringLength(320)]
    public string SeoDescription { get; set; } = string.Empty;

    public bool IsPublished { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? PublishedAtUtc { get; set; }

    public ContentCategory? Category { get; set; }
    public MediaAsset? FeaturedMedia { get; set; }
}
