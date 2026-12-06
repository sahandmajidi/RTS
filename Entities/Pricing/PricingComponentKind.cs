using System.ComponentModel.DataAnnotations;

namespace Entities.Pricing;

public enum PricingComponentKind
{
    [Display(Name = "میلگرد به‌ازای کیلوگرم")]
    RebarPerKilogram = 1,

    [Display(Name = "سیم زیگزاگ به‌ازای کیلوگرم")]
    ZigzagWirePerKilogram = 2,

    [Display(Name = "بتن به‌ازای مترمکعب")]
    ConcretePerCubicMeter = 3,

    [Display(Name = "دستمزد به‌ازای متر")]
    LaborPerMeter = 4,

    [Display(Name = "سربار به‌ازای متر")]
    OverheadPerMeter = 5,

    [Display(Name = "بسته‌بندی به‌ازای عدد")]
    PackagingPerPiece = 6,

    [Display(Name = "حمل به‌ازای متر")]
    TransportPerMeter = 7,

    [Display(Name = "سایر هزینه‌ها به‌ازای متر")]
    OtherPerMeter = 8,

    [Display(Name = "قیمت خرید به‌ازای متر")]
    PurchasePerMeter = 9,

    [Display(Name = "گزینه میلگرد تیرچه")]
    TircheRebarOption = 10,

    [Display(Name = "گزینه زیگزاگ تیرچه")]
    TircheZigzagOption = 11,

    [Display(Name = "گزینه عرض پاشنه تیرچه")]
    TircheHeelOption = 12
}
