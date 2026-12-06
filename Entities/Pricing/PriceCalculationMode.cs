using System.ComponentModel.DataAnnotations;

namespace Entities.Pricing;

public enum PriceCalculationMode
{
    [Display(Name = "بهای تمام‌شده تولید")]
    Production = 1,

    [Display(Name = "برآورد قیمت خرید")]
    Purchase = 2,

    [Display(Name = "محاسبه فرمول قیمت تیرچه")]
    TircheFormula = 3
}
