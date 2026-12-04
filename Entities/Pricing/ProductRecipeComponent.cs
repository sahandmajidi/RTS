using System.ComponentModel.DataAnnotations;
using Entities.Common;

namespace Entities.Pricing;

public sealed class ProductRecipeComponent : IEntity
{
    public int Id { get; set; }

    public int TircheProductId { get; set; }
    public TircheProduct TircheProduct { get; set; } = null!;

    public PricingComponentKind Kind { get; set; }
    public PricingConsumptionBasis ConsumptionBasis { get; set; } = PricingConsumptionBasis.PerMeter;

    [Required, StringLength(60)]
    public string SpecificationCode { get; set; } = string.Empty;

    [Required, StringLength(160)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(30)]
    public string Unit { get; set; } = string.Empty;

    public decimal QuantityPerMeter { get; set; }
    public decimal WastePercent { get; set; }
    public int SortOrder { get; set; }
}
