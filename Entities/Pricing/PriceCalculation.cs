using System.ComponentModel.DataAnnotations;
using Entities.Common;

namespace Entities.Pricing;

public sealed class PriceCalculation : IEntity
{
    public int Id { get; set; }

    [Required, StringLength(24)]
    public string TrackingCode { get; set; } = string.Empty;

    public PriceCalculationMode Mode { get; set; }
    public int TircheProductId { get; set; }

    [Required, StringLength(40)]
    public string ProductCodeSnapshot { get; set; } = string.Empty;

    [Required, StringLength(160)]
    public string ProductTitleSnapshot { get; set; } = string.Empty;

    [Required, StringLength(12)]
    public string CurrencySnapshot { get; set; } = string.Empty;

    public decimal LengthMeters { get; set; }
    public int Quantity { get; set; }

    [StringLength(100)]
    public string City { get; set; } = string.Empty;

    public decimal TotalAmount { get; set; }
    public decimal AmountPerMeter { get; set; }
    public decimal AmountPerPiece { get; set; }
    public DateTime CalculatedAtUtc { get; set; } = DateTime.UtcNow;

    public List<PriceCalculationLine> Lines { get; set; } = [];
}
