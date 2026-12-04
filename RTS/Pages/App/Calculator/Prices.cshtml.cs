using System.ComponentModel.DataAnnotations;
using Entities.Pricing;
using Microsoft.AspNetCore.Mvc;
using Services.Pricing;
using Web.Common.Extensions;

namespace RTS.Pages.App.Calculator;

public sealed class PricesModel(IRtsPricingService pricingService) : RtsPermissionPageModel
{
    protected override string RequiredPermission => "rts.pricing.manage";

    [BindProperty]
    public PricingRate Rate { get; set; } = new()
    {
        ValidFrom = DateOnly.FromDateTime(DateTime.UtcNow),
        Currency = "تومان"
    };

    public IReadOnlyList<PricingRate> RateHistory { get; private set; } = [];
    public IReadOnlyList<PriceCalculation> RecentCalculations { get; private set; } = [];
    public DateOnly TodayUtc { get; } = DateOnly.FromDateTime(DateTime.UtcNow);

    public void OnGet() => LoadData();

    public IActionResult OnPostAdd()
    {
        if (!ModelState.IsValid)
        {
            LoadData();
            return Page();
        }

        try
        {
            var actor = HttpContext.GetActor();
            pricingService.AddRate(Rate, actor?.FullName ?? "پنل مدیریت");
            TempData["SuccessMessage"] = "نسخه جدید نرخ ثبت شد؛ نسخه‌های قبلی در تاریخچه باقی ماندند.";
            return RedirectToPage();
        }
        catch (InvalidOperationException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            LoadData();
            return Page();
        }
    }

    public string KindTitle(PricingComponentKind kind)
    {
        var member = typeof(PricingComponentKind).GetMember(kind.ToString()).FirstOrDefault();
        return member?.GetCustomAttributes(typeof(DisplayAttribute), false)
                   .OfType<DisplayAttribute>()
                   .FirstOrDefault()?.GetName() ?? kind.ToString();
    }

    public bool IsActiveToday(PricingRate rate) =>
        rate.ValidFrom <= TodayUtc && (rate.ValidUntil is null || rate.ValidUntil >= TodayUtc);

    private void LoadData()
    {
        RateHistory = pricingService.GetRateHistory();
        RecentCalculations = pricingService.GetRecentCalculations();
    }
}
