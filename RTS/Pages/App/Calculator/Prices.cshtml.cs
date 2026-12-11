using Entities.Pricing;
using Microsoft.AspNetCore.Mvc;
using Services.Pricing;
using Web.Common.Extensions;

namespace RTS.Pages.App.Calculator;

public sealed class PricesModel(IRtsPricingService pricingService) : RtsPermissionPageModel
{
    protected override string RequiredPermission => "rts.pricing.manage";

    [BindProperty]
    public List<RateInput> RateInputs { get; set; } = [];

    public void OnGet() => LoadData();

    public async Task<IActionResult> OnPostSaveAsync()
    {
        var definitions = GetRateDefinitions();
        if (RateInputs.Count != definitions.Count)
            ModelState.AddModelError(string.Empty, "فهرست نرخ‌ها معتبر نیست؛ صفحه را تازه‌سازی کنید.");

        var count = Math.Min(RateInputs.Count, definitions.Count);
        for (var index = 0; index < count; index++)
        {
            var input = RateInputs[index];
            var definition = definitions[index];
            if (input.Kind != definition.Kind ||
                !string.Equals(input.SpecificationCode, definition.SpecificationCode, StringComparison.OrdinalIgnoreCase))
                ModelState.AddModelError(string.Empty, "فهرست نرخ‌ها تغییر کرده است؛ صفحه را تازه‌سازی کنید.");

            if (input.Amount is null or <= 0)
                ModelState.AddModelError($"RateInputs[{index}].Amount", "قیمت باید بیشتر از صفر باشد.");
        }

        if (!ModelState.IsValid)
        {
            LoadData();
            return Page();
        }

        var rates = definitions.Select((definition, index) => new PricingRate
        {
            Kind = definition.Kind,
            SpecificationCode = definition.SpecificationCode,
            Title = definition.Title,
            Unit = definition.Unit,
            Currency = "تومان",
            Amount = RateInputs[index].Amount!.Value,
            City = string.Empty,
            ValidFrom = DateOnly.FromDateTime(DateTime.UtcNow),
            Source = "ثبت دستی از پنل مدیریت",
            Notes = definition.Notes
        }).ToArray();

        try
        {
            var actor = HttpContext.GetActor();
            var countUpdated = await pricingService.ImportRatesAsync(rates, actor?.FullName ?? "پنل مدیریت");
            TempData["SuccessMessage"] = countUpdated == 0
                ? "قیمت‌ها با مقادیر فعلی یکسان بودند و تغییری ثبت نشد."
                : $"قیمت {countUpdated} مورد به‌روزرسانی شد؛ تاریخچهٔ نرخ‌ها در پنل قابل مشاهده است.";
            return RedirectToPage();
        }
        catch (InvalidOperationException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            LoadData();
            return Page();
        }
    }

    public static bool IsCalculatorRate(PricingComponentKind kind) => kind is
        PricingComponentKind.TircheRebarOption or
        PricingComponentKind.ZigzagWirePerKilogram or
        PricingComponentKind.TircheHeelOption;

    private void LoadData() => RateInputs = GetRateDefinitions()
        .Select(rate => new RateInput
        {
            Kind = rate.Kind,
            SpecificationCode = rate.SpecificationCode,
            Title = rate.Title,
            Unit = rate.Unit,
            Amount = rate.Amount
        })
        .ToList();

    private List<PricingRate> GetRateDefinitions()
    {
        var definitions = pricingService.GetLatestRateSet()
            .Where(rate => string.IsNullOrWhiteSpace(rate.City) && IsCalculatorRate(rate.Kind))
            .ToDictionary(rate => (rate.Kind, rate.SpecificationCode), rate => rate);

        foreach (var rate in StarterSpecifications())
        {
            var key = (rate.Kind, rate.SpecificationCode);
            if (!definitions.ContainsKey(key))
                definitions.Add(key, rate);
        }

        foreach (var kind in Enum.GetValues<PricingComponentKind>().Where(IsCalculatorRate))
        {
            foreach (var activeRate in pricingService.GetRateOptions(kind))
                definitions[(activeRate.Kind, activeRate.SpecificationCode)] = activeRate;
        }

        return definitions.Values
            .OrderBy(rate => rate.Kind)
            .ThenBy(rate => rate.Title)
            .ToList();
    }

    private static IReadOnlyList<PricingRate> StarterSpecifications() =>
    [
        Starter(PricingComponentKind.TircheRebarOption, "REBAR-08", "میلگرد A36 سایز ۸", 55350m, "تومان/متر"),
        Starter(PricingComponentKind.TircheRebarOption, "REBAR-10", "میلگرد A36 سایز ۱۰", 83437.5m, "تومان/متر"),
        Starter(PricingComponentKind.TircheRebarOption, "REBAR-12", "میلگرد A36 سایز ۱۲", 120150m, "تومان/متر"),
        Starter(PricingComponentKind.TircheRebarOption, "REBAR-14", "میلگرد A36 سایز ۱۴", 157380m, "تومان/متر"),
        Starter(PricingComponentKind.TircheRebarOption, "REBAR-16", "میلگرد A36 سایز ۱۶", 206400m, "تومان/متر"),
        Starter(PricingComponentKind.ZigzagWirePerKilogram, "ZIGZAG-WIRE", "قیمت سیم زیگزاگ", 147000m, "تومان/کیلوگرم"),
        Starter(PricingComponentKind.TircheHeelOption, "HEEL-14", "پاشنه ۱۴ سانتی‌متر", 70000m, "تومان/متر"),
        Starter(PricingComponentKind.TircheHeelOption, "HEEL-12", "پاشنه ۱۲ سانتی‌متر", 60000m, "تومان/متر")
    ];

    private static PricingRate Starter(PricingComponentKind kind, string code, string title, decimal amount, string unit) => new()
    {
        Kind = kind,
        SpecificationCode = code,
        Title = title,
        Unit = unit,
        Amount = amount,
        Currency = "تومان",
        Source = "وب‌سایت قدیمی جمال رحیمی"
    };

    public sealed class RateInput
    {
        public PricingComponentKind Kind { get; set; }
        public string SpecificationCode { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public decimal? Amount { get; set; }
    }
}
