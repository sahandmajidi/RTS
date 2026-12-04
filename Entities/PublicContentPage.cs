using System.ComponentModel.DataAnnotations;
using Entities.Common;

namespace Entities;

public class PublicContentPage : IEntity
{
    public int Id { get; set; }

    [Required, StringLength(80)]
    public string Slug { get; set; } = string.Empty;

    [Required, StringLength(160)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(240)]
    public string Heading { get; set; } = string.Empty;

    [Required, StringLength(1000)]
    public string Summary { get; set; } = string.Empty;

    public string Body { get; set; } = string.Empty;
    public string Highlights { get; set; } = string.Empty;

    [StringLength(160)]
    public string SeoTitle { get; set; } = string.Empty;

    [StringLength(320)]
    public string SeoDescription { get; set; } = string.Empty;

    [StringLength(500)]
    public string SeoCanonicalUrl { get; set; } = string.Empty;

    public bool IsPublished { get; set; } = true;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}
