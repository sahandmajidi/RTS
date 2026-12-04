using System.ComponentModel.DataAnnotations;
using Entities.Common;

namespace Entities.Assessment;

public sealed class LeadActivity : IEntity
{
    public int Id { get; set; }
    public int LeadId { get; set; }
    public LeadActivityType Type { get; set; }

    [Required, StringLength(1000)]
    public string Description { get; set; } = string.Empty;

    [StringLength(120)]
    public string PerformedBy { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? DueAtUtc { get; set; }
    public bool IsCompleted { get; set; }
}
