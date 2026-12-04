using System.ComponentModel.DataAnnotations;

namespace Entities.Pricing;

public enum PricingConsumptionBasis
{
    [Display(Name = "برای هر متر محصول")]
    PerMeter = 1,

    [Display(Name = "برای هر شاخه محصول")]
    PerPiece = 2
}
