using System.ComponentModel.DataAnnotations;
using Entities.Common;

namespace Entities.Pricing;

public sealed class PriceCalculationLine : IEntity
{
    public int Id { get; set; }

    public int PriceCalculationId { get; set; }
    public PriceCalculation PriceCalculation { get; set; } = null!;

    public int? PricingRateId { get; set; }
    public PricingRate? PricingRate { get; set; }

    public PricingComponentKind Kind { get; set; }

    [Required, StringLength(60)]
    public string SpecificationCode { get; set; } = string.Empty;

    [Required, StringLength(160)]
    public string TitleSnapshot { get; set; } = string.Empty;

    [Required, StringLength(30)]
    public string UnitSnapshot { get; set; } = string.Empty;

    [Required, StringLength(12)]
    public string CurrencySnapshot { get; set; } = string.Empty;

    public decimal Quantity { get; set; }
    public decimal RateAmount { get; set; }
    public decimal LineAmount { get; set; }
}
