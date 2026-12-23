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

    [BindProperty]
    public NewRebarInput NewRebar { get; set; } = new();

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

            if (input.Kind != PricingComponentKind.TircheHeelOption && input.Amount is null && input.KilogramsPerMeter is null)
                continue;

            if (input.Kind != PricingComponentKind.TircheHeelOption && (input.KilogramsPerMeter is null or <= 0))
                ModelState.AddModelError($"RateInputs[{index}].KilogramsPerMeter", "وزن هر متر باید بیشتر از صفر باشد.");

            if (input.Amount is null or <= 0)
                ModelState.AddModelError($"RateInputs[{index}].Amount", "قیمت باید بیشتر از صفر باشد.");
        }

        var newCode = (NewRebar.Code ?? string.Empty).Trim().ToUpperInvariant();
        var hasNewRebar = newCode.Length > 0 || !string.IsNullOrWhiteSpace(NewRebar.Title) || NewRebar.Amount.HasValue || NewRebar.KilogramsPerMeter.HasValue;
        if (hasNewRebar)
        {
            if (!System.Text.RegularExpressions.Regex.IsMatch(newCode, "^REBAR-[A-Z0-9._-]+$"))
                ModelState.AddModelError("NewRebar.Code", "کد باید با REBAR- شروع شود و فقط حروف انگلیسی، عدد، نقطه، خط تیره و زیرخط داشته باشد.");
            if (definitions.Any(rate => rate.Kind == PricingComponentKind.TircheRebarOption && rate.SpecificationCode.Equals(newCode, StringComparison.OrdinalIgnoreCase)))
                ModelState.AddModelError("NewRebar.Code", "این کد قبلاً ثبت شده است.");
            if (string.IsNullOrWhiteSpace(NewRebar.Title) || NewRebar.Title.Length > 160 || newCode.Length > 60)
                ModelState.AddModelError("NewRebar.Title", "عنوان معتبر وارد کنید.");
            if (NewRebar.Amount is null or <= 0)
                ModelState.AddModelError("NewRebar.Amount", "قیمت هر کیلوگرم باید بیشتر از صفر باشد.");
            if (NewRebar.KilogramsPerMeter is null or <= 0)
                ModelState.AddModelError("NewRebar.KilogramsPerMeter", "وزن هر متر باید بیشتر از صفر باشد.");
        }

        if (!ModelState.IsValid)
        {
            RestoreLabels(definitions);
            return Page();
        }

        var rates = definitions.Select((definition, index) => new { definition, index })
            .Where(item => RateInputs[item.index].Amount.HasValue)
            .Select(item => new PricingRate
        {
            Kind = item.definition.Kind,
            SpecificationCode = item.definition.SpecificationCode,
            Title = item.definition.Title,
            Unit = item.definition.Kind == PricingComponentKind.TircheHeelOption ? "تومان/متر" : "تومان/کیلوگرم",
            KilogramsPerMeter = RateInputs[item.index].KilogramsPerMeter,
            Currency = "تومان",
            Amount = RateInputs[item.index].Amount!.Value,
            City = string.Empty,
            ValidFrom = DateOnly.FromDateTime(DateTime.UtcNow),
            Source = "ثبت دستی از پنل مدیریت",
            Notes = item.definition.Notes
        }).ToList();

        if (hasNewRebar)
            rates.Add(new PricingRate { Kind = PricingComponentKind.TircheRebarOption, SpecificationCode = newCode,
                Title = NewRebar.Title!.Trim(), Unit = "تومان/کیلوگرم", Currency = "تومان", Amount = NewRebar.Amount!.Value,
                KilogramsPerMeter = NewRebar.KilogramsPerMeter, ValidFrom = DateOnly.FromDateTime(DateTime.UtcNow), Source = "ثبت دستی از پنل مدیریت" });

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
            RestoreLabels(definitions);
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
            Amount = rate.Kind == PricingComponentKind.TircheRebarOption && rate.Unit == "تومان/متر" || rate.Amount <= 0 ? null : rate.Amount,
            KilogramsPerMeter = rate.KilogramsPerMeter,
            PreviousPerMeter = rate.Kind == PricingComponentKind.TircheRebarOption && rate.Unit == "تومان/متر" ? rate.Amount : null
        })
        .ToList();

    private void RestoreLabels(List<PricingRate> definitions)
    {
        for (var index = 0; index < Math.Min(RateInputs.Count, definitions.Count); index++)
        {
            RateInputs[index].Title = definitions[index].Title;
            RateInputs[index].Unit = definitions[index].Unit;
            RateInputs[index].PreviousPerMeter = definitions[index].Kind == PricingComponentKind.TircheRebarOption &&
                                                 definitions[index].Unit == "تومان/متر"
                ? definitions[index].Amount
                : null;
        }
    }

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

        definitions.Remove((PricingComponentKind.ZigzagWirePerKilogram, "ZIGZAG-WIRE"));
        var shared = pricingService.GetRateOptions(PricingComponentKind.ZigzagWirePerKilogram)
            .FirstOrDefault(rate => rate.SpecificationCode == "ZIGZAG-WIRE");
        foreach (var zigzag in pricingService.GetZigzagSpecifications())
        {
            var key = (PricingComponentKind.ZigzagWirePerKilogram, zigzag.Code);
            if (!definitions.ContainsKey(key))
                definitions[key] = new PricingRate { Kind = key.Item1, SpecificationCode = zigzag.Code, Title = zigzag.Title,
                    Unit = "تومان/کیلوگرم", Amount = zigzag.KilogramsPerTirche is > 0 ? shared?.Amount ?? 0 : 0,
                    KilogramsPerMeter = shared is null ? null : zigzag.KilogramsPerTirche };
        }

        foreach (var kind in Enum.GetValues<PricingComponentKind>().Where(IsCalculatorRate))
        {
            foreach (var activeRate in pricingService.GetRateOptions(kind))
                if (activeRate.SpecificationCode != "ZIGZAG-WIRE")
                    definitions[(activeRate.Kind, activeRate.SpecificationCode)] = activeRate;
        }

        return definitions.Values
            .OrderBy(rate => rate.Kind)
            .ThenBy(rate => rate.Title)
            .ToList();
    }

    private static IReadOnlyList<PricingRate> StarterSpecifications() =>
    [
        Starter(PricingComponentKind.TircheRebarOption, "REBAR-08", "میلگرد سایز ۸", 55350m, "تومان/متر"),
        Starter(PricingComponentKind.TircheRebarOption, "REBAR-10", "میلگرد سایز ۱۰", 83437.5m, "تومان/متر"),
        Starter(PricingComponentKind.TircheRebarOption, "REBAR-12", "میلگرد سایز ۱۲", 120150m, "تومان/متر"),
        Starter(PricingComponentKind.TircheRebarOption, "REBAR-14", "میلگرد سایز ۱۴", 157380m, "تومان/متر"),
        Starter(PricingComponentKind.TircheRebarOption, "REBAR-16", "میلگرد سایز ۱۶", 206400m, "تومان/متر"),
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
        public string? Title { get; set; }
        public string? Unit { get; set; }
        public decimal? Amount { get; set; }
        public decimal? KilogramsPerMeter { get; set; }
        public decimal? PreviousPerMeter { get; set; }
    }

    public sealed class NewRebarInput
    {
        public string? Code { get; set; }
        public string? Title { get; set; }
        public decimal? Amount { get; set; }
        public decimal? KilogramsPerMeter { get; set; }
    }
}
