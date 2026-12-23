using System.ComponentModel.DataAnnotations;
using Entities.Common;

namespace Entities.Pricing;

public sealed class PricingRate : IEntity
{
    public int Id { get; set; }

    public PricingComponentKind Kind { get; set; }

    [Required, StringLength(60)]
    public string SpecificationCode { get; set; } = string.Empty;

    [Required, StringLength(160)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(30)]
    public string Unit { get; set; } = string.Empty;

    [Required, StringLength(12)]
    public string Currency { get; set; } = "تومان";

    public decimal Amount { get; set; }

    public decimal? KilogramsPerMeter { get; set; }

    [StringLength(100)]
    public string City { get; set; } = string.Empty;

    public DateOnly ValidFrom { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);
    public DateOnly? ValidUntil { get; set; }

    [StringLength(160)]
    public string Source { get; set; } = string.Empty;

    [StringLength(1000)]
    public string Notes { get; set; } = string.Empty;

    [StringLength(120)]
    public string RecordedBy { get; set; } = string.Empty;

    public int VersionNumber { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
