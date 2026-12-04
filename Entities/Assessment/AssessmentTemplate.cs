using System.ComponentModel.DataAnnotations;
using Entities.Common;

namespace Entities.Assessment;

public sealed class AssessmentTemplate : IEntity
{
    public int Id { get; set; }

    [Required, StringLength(60)]
    public string Code { get; set; } = string.Empty;

    [Required, StringLength(160)]
    public string Title { get; set; } = string.Empty;

    [StringLength(1000)]
    public string Introduction { get; set; } = string.Empty;

    public bool IsPublished { get; set; }
    public decimal NeedsAttentionBelowPercent { get; set; } = 40;
    public decimal ReadyToGrowAtPercent { get; set; } = 70;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}
