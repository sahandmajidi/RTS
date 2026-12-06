using Entities.Pricing;
using Microsoft.AspNetCore.Mvc;
using Services.Pricing;

namespace RTS.Pages.App.Calculator;

public sealed class HistoryModel(IRtsPricingService pricingService) : RtsPermissionPageModel
{
    protected override string RequiredPermission => "rts.pricing.manage";

    public IReadOnlyList<PricingRate> RateHistory { get; private set; } = [];
    public IReadOnlyList<PriceCalculation> RecentCalculations { get; private set; } = [];

    public void OnGet()
    {
        RateHistory = pricingService.GetRateHistory()
            .Where(rate => PricesModel.IsCalculatorRate(rate.Kind))
            .ToList();
        RecentCalculations = pricingService.GetRecentCalculations()
            .Where(item => item.Mode == PriceCalculationMode.TircheFormula)
            .ToList();
    }

    public static string KindTitle(PricingComponentKind kind) => kind switch
    {
        PricingComponentKind.TircheRebarOption => "میلگرد A36",
        PricingComponentKind.ZigzagWirePerKilogram => "سیم زیگزاگ",
        PricingComponentKind.TircheHeelOption => "هزینهٔ تولید پاشنه",
        _ => kind.ToString()
    };
}
