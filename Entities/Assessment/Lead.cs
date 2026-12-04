using System.ComponentModel.DataAnnotations;
using Entities.Common;

namespace Entities.Assessment;

public sealed class Lead : IEntity
{
    public int Id { get; set; }
    public int? AssessmentSubmissionId { get; set; }

    [Required, StringLength(160)]
    public string ContactName { get; set; } = string.Empty;

    [Required, StringLength(30)]
    public string Phone { get; set; } = string.Empty;

    [StringLength(160)]
    public string Company { get; set; } = string.Empty;

    [StringLength(100)]
    public string City { get; set; } = string.Empty;

    [Required, StringLength(60)]
    public string Source { get; set; } = string.Empty;

    public LeadStatus Status { get; set; } = LeadStatus.New;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
