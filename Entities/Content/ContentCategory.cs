using System.ComponentModel.DataAnnotations;
using Entities.Common;

namespace Entities.Content;

public sealed class ContentCategory : IEntity
{
    public int Id { get; set; }

    public ContentCategoryKind Kind { get; set; }

    [Required, StringLength(120)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(120), RegularExpression("^[a-z0-9]+(?:-[a-z0-9]+)*$")]
    public string Slug { get; set; } = string.Empty;

    [StringLength(500)]
    public string Description { get; set; } = string.Empty;

    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
}
