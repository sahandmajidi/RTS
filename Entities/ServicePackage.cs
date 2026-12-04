using System.ComponentModel.DataAnnotations;
using Entities.Common;

namespace Entities;

public class ServicePackage : IEntity
{
    public int Id { get; set; }

    [Required, StringLength(100), RegularExpression("^[a-z0-9]+(?:-[a-z0-9]+)*$")]
    public string Slug { get; set; } = string.Empty;

    [Required, StringLength(160)]
    public string Title { get; set; } = string.Empty;

    [StringLength(120)]
    public string Eyebrow { get; set; } = string.Empty;

    [StringLength(20)]
    public string Icon { get; set; } = "◈";

    [Required, StringLength(600)]
    public string Summary { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    [StringLength(120)]
    public string Duration { get; set; } = string.Empty;

    public string Highlights { get; set; } = string.Empty;

    [StringLength(100)]
    public string CallToAction { get; set; } = "درخواست مشاوره";

    public int SortOrder { get; set; }
    public bool IsPublished { get; set; } = true;

    [StringLength(160)]
    public string SeoTitle { get; set; } = string.Empty;

    [StringLength(320)]
    public string SeoDescription { get; set; } = string.Empty;

    [StringLength(500)]
    public string SeoCanonicalUrl { get; set; } = string.Empty;

    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}
