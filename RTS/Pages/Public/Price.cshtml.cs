using System.ComponentModel.DataAnnotations;
using Entities.Pricing;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Services.Pricing;

namespace RTS.Pages.Public;

public sealed class PriceModel(IRtsPricingService pricingService) : PublicPageModel
{
    [BindProperty]
    public CalculatorInput Input { get; set; } = new();

    public IReadOnlyList<TircheProduct> Products { get; private set; } = [];
    public PriceCalculation? Calculation { get; private set; }
    public string? LookupMessage { get; private set; }
    public List<SelectListItem> ProductOptions => Products.Select(item => new SelectListItem
    {
        Value = item.Id.ToString(),
        Text = item.Title
    }).ToList();

    public IActionResult OnGet(string? trackingCode)
    {
        LoadProducts();
        ViewData["Title"] = "محاسبه قیمت تیرچه";
        ViewData["SeoTitle"] = "محاسبه قیمت تیرچه | جمال رحیمی";
        ViewData["MetaDescription"] = "برآورد بهای تمام‌شده یا قیمت خرید تیرچه بر اساس recipe محصول و نرخ‌های فعال ثبت‌شده.";
        ViewData["CanonicalUrl"] = "https://jamalrahimi.com/price";

        if (!string.IsNullOrWhiteSpace(trackingCode))
        {
            Calculation = pricingService.GetCalculation(trackingCode.Trim().ToUpperInvariant());
            if (Calculation is null)
                LookupMessage = "محاسبه‌ای با این کد پیگیری پیدا نشد.";
        }

        return Page();
    }

    public IActionResult OnPostCalculate()
    {
        LoadProducts();
        ViewData["Title"] = "محاسبه قیمت تیرچه";
        ViewData["SeoTitle"] = "محاسبه قیمت تیرچه | جمال رحیمی";
        ViewData["MetaDescription"] = "برآورد بهای تمام‌شده یا قیمت خرید تیرچه بر اساس recipe محصول و نرخ‌های فعال ثبت‌شده.";
        ViewData["CanonicalUrl"] = "https://jamalrahimi.com/price";

        if (!ModelState.IsValid)
            return Page();

        var outcome = pricingService.Calculate(new PriceCalculationRequest(
            Input.Mode,
            Input.ProductId,
            Input.LengthMeters,
            Input.Quantity,
            Input.City));

        if (!outcome.Succeeded)
        {
            ModelState.AddModelError(string.Empty, outcome.Error ?? "محاسبه انجام نشد.");
            return Page();
        }

        return RedirectToPage(new { trackingCode = outcome.Calculation!.TrackingCode });
    }

    private void LoadProducts() => Products = pricingService.GetEnabledProducts();

    public sealed class CalculatorInput
    {
        [EnumDataType(typeof(PriceCalculationMode))]
        public PriceCalculationMode Mode { get; set; } = PriceCalculationMode.Production;

        [Range(1, int.MaxValue, ErrorMessage = "یک محصول را انتخاب کنید.")]
        public int ProductId { get; set; }

        [Range(typeof(decimal), "0.01", "1000", ErrorMessage = "طول هر تیرچه باید بیشتر از صفر باشد.")]
        public decimal LengthMeters { get; set; }

        [Range(1, 100000, ErrorMessage = "تعداد باید بین ۱ تا ۱۰۰٬۰۰۰ باشد.")]
        public int Quantity { get; set; }

        [StringLength(100)]
        public string City { get; set; } = string.Empty;
    }
}
