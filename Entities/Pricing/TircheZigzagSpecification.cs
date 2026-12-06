using System.ComponentModel.DataAnnotations;
using Entities.Common;

namespace Entities.Pricing;

public sealed class TircheZigzagSpecification : IEntity
{
    public int Id { get; set; }

    [Required, StringLength(60), RegularExpression("^[A-Z0-9][A-Z0-9._-]*$")]
    public string Code { get; set; } = string.Empty;

    [Required, StringLength(160)]
    public string Title { get; set; } = string.Empty;

    public decimal? KilogramsPerTirche { get; set; }

    public bool IsEnabled { get; set; } = true;

    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}
