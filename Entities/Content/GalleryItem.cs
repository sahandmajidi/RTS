using System.ComponentModel.DataAnnotations;
using Entities.Common;

namespace Entities.Content;

public sealed class GalleryItem : IEntity
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public int MediaAssetId { get; set; }

    [Required, StringLength(180)]
    public string Title { get; set; } = string.Empty;

    [StringLength(800)]
    public string Caption { get; set; } = string.Empty;

    public int SortOrder { get; set; }
    public bool IsPublished { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? PublishedAtUtc { get; set; }

    public ContentCategory? Category { get; set; }
    public MediaAsset? MediaAsset { get; set; }
}
