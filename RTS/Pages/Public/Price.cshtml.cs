using System.ComponentModel.DataAnnotations;
using System.Globalization;
using Entities.Pricing;
using Microsoft.AspNetCore.Mvc;
using Services.Pricing;

namespace RTS.Pages.Public;

public sealed class PriceModel(IRtsPricingService pricingService) : PublicPageModel
{
    [BindProperty]
    public CalculatorInput Input { get; set; } = new();

    public IReadOnlyList<PricingOption> BottomRebarOptions { get; private set; } = [];
    public IReadOnlyList<PricingOption> TopRebarOptions { get; private set; } = [];
    public IReadOnlyList<ZigzagOption> ZigzagOptions { get; private set; } = [];
    public IReadOnlyList<PricingOption> HeelOptions { get; private set; } = [];
    public IReadOnlyList<PricingOption> ReinforcementOptions { get; private set; } = [];
    public bool HasEnabledProduct { get; private set; }
    public decimal ZigzagPricePerKilogram { get; private set; }
    public bool HasFormulaRateOptions => BottomRebarOptions.Count > 0 && ZigzagOptions.Count > 0 && HeelOptions.Count > 0;
    public IReadOnlyList<(string Title, int Value)> ReinforcementPercentOptions { get; } =
    [
        ("۵۵٪", 55), ("۶۰٪", 60), ("۷۰٪", 70), ("۸۰٪", 80), ("۹۰٪", 90), ("۱۰۰٪", 100)
    ];
    public IReadOnlyList<TircheTrussHeightOption> TrussHeightOptions => TircheTrussHeightCatalog.Options;
    public IActionResult OnGet()
    {
        LoadPageData();
        SetSeoMetadata();
        return Page();
    }

    public IActionResult OnPostCalculate()
    {
        LoadPageData();
        SetSeoMetadata();

        if (string.IsNullOrWhiteSpace(Input.BottomRebarCode))
            ModelState.AddModelError("Input.BottomRebarCode", "میلگرد پایین را انتخاب کنید.");
        if (string.IsNullOrWhiteSpace(Input.TopRebarCode))
            ModelState.AddModelError("Input.TopRebarCode", "میلگرد بالا را انتخاب کنید.");
        if (string.IsNullOrWhiteSpace(Input.ZigzagCode))
            ModelState.AddModelError("Input.ZigzagCode", "زیگزاگ را انتخاب کنید.");
        if (string.IsNullOrWhiteSpace(Input.HeelCode))
            ModelState.AddModelError("Input.HeelCode", "پاشنه را انتخاب کنید.");
        if (TircheTrussHeightCatalog.Find(Input.TrussHeightCode) is null)
            ModelState.AddModelError("Input.TrussHeightCode", "ارتفاع خرپا را انتخاب کنید.");
        if ((!string.IsNullOrWhiteSpace(Input.Reinforcement1Code) && Input.Reinforcement1Percent is not (55 or 60 or 70 or 80 or 90 or 100)) ||
            (string.IsNullOrWhiteSpace(Input.Reinforcement1Code) && Input.Reinforcement1Percent != 0))
            ModelState.AddModelError("Input.Reinforcement1Percent", "درصد تقویت اول را با گزینهٔ انتخابی هماهنگ کنید.");
        if ((!string.IsNullOrWhiteSpace(Input.Reinforcement2Code) && Input.Reinforcement2Percent is not (55 or 60 or 70 or 80 or 90 or 100)) ||
            (string.IsNullOrWhiteSpace(Input.Reinforcement2Code) && Input.Reinforcement2Percent != 0))
            ModelState.AddModelError("Input.Reinforcement2Percent", "درصد تقویت دوم را با گزینهٔ انتخابی هماهنگ کنید.");

        if (!ModelState.IsValid)
            return Page();

        var outcome = pricingService.Calculate(new PriceCalculationRequest(
            PriceCalculationMode.TircheFormula,
            0,
            Input.LengthMeters,
            Input.Quantity,
            string.Empty,
            Input.BottomRebarCode,
            Input.TopRebarCode,
            Input.ZigzagCode,
            Input.HeelCode,
            Input.Reinforcement1Code,
            Input.Reinforcement1Percent,
            Input.Reinforcement2Code,
            Input.Reinforcement2Percent,
            Input.TrussHeightCode));

        if (!outcome.Succeeded)
        {
            ModelState.AddModelError(string.Empty, outcome.Error ?? "برآورد انجام نشد.");
            return Page();
        }

        return Page();
    }

    private void LoadPageData()
    {
        HasEnabledProduct = pricingService.GetEnabledProducts().Count > 0;
        BottomRebarOptions = Options(PricingComponentKind.TircheRebarOption);
        TopRebarOptions = BottomRebarOptions;
        ReinforcementOptions = BottomRebarOptions;
        var zigzagRates = pricingService.GetRateOptions(PricingComponentKind.ZigzagWirePerKilogram);
        var zigzagRate = zigzagRates
            .SingleOrDefault(item => item.SpecificationCode == "ZIGZAG-WIRE");
        ZigzagPricePerKilogram = zigzagRate?.Unit.Equals("تومان/کیلوگرم", StringComparison.OrdinalIgnoreCase) == true
            ? zigzagRate.Amount
            : 0;
        ZigzagOptions = pricingService.GetZigzagSpecifications(enabledOnly: true)
            .Select(item => new { Spec = item, Rate = zigzagRates.FirstOrDefault(rate => rate.SpecificationCode == item.Code) ?? zigzagRate })
            .Where(item => item.Rate is not null && (item.Rate.KilogramsPerMeter ?? item.Spec.KilogramsPerTirche) is > 0)
            .Select(item => new ZigzagOption(item.Spec.Code, item.Spec.Title, (item.Rate!.KilogramsPerMeter ?? item.Spec.KilogramsPerTirche)!.Value, item.Rate.Amount))
            .ToList();
        HeelOptions = Options(PricingComponentKind.TircheHeelOption);
    }

    private IReadOnlyList<PricingOption> Options(PricingComponentKind kind) => pricingService
        .GetRateOptions(kind)
        .Where(item => kind != PricingComponentKind.TircheRebarOption || item.Unit == "تومان/متر" || item.KilogramsPerMeter > 0)
        .Select(item => new PricingOption(item.SpecificationCode, item.Title, item.Amount * (item.Unit == "تومان/کیلوگرم" ? item.KilogramsPerMeter ?? 0 : 1), item.Unit))
        .ToList();

    private void SetSeoMetadata()
    {
        ViewData["Title"] = "برآورد قیمت تیرچه";
        ViewData["SeoTitle"] = "برآورد قیمت تیرچه | قیمت هر متر، هر شاخه و سفارش";
        ViewData["MetaDescription"] = "با وارد کردن مشخصات تیرچه، برآورد قیمت هر متر، هر شاخه و کل سفارش را بر پایهٔ نرخ روز میلگرد، زیگزاگ و هزینهٔ تولید پاشنه ببینید.";
        ViewData["CanonicalUrl"] = "https://jamalrahimi.com/price";
    }

    public sealed record PricingOption(
        string Code,
        string Title,
        decimal Amount,
        string Unit);

    public sealed record ZigzagOption(string Code, string Title, decimal KilogramsPerTirche, decimal Amount);

    public static string PersianDigits(string value) => string.Concat(value.Select(c => c switch
    {
        >= '0' and <= '9' => (char)('۰' + c - '0'),
        >= '٠' and <= '٩' => (char)('۰' + c - '٠'),
        _ => c
    }));

    public string RebarDisplayTitle(PricingOption option)
    {
        const string prefix = "REBAR-";
        if (option.Code.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) &&
            int.TryParse(option.Code.AsSpan(prefix.Length), NumberStyles.Integer, CultureInfo.InvariantCulture, out var size))
            return PersianDigits($"میلگرد سایز {size}");

        return PersianDigits(option.Title);
    }

    public sealed class CalculatorInput
    {
        [Range(typeof(decimal), "1", "12", ErrorMessage = "طول هر تیرچه باید بین ۱ تا ۱۲ متر باشد.")]
        public decimal LengthMeters { get; set; } = 1m;

        [Range(1, 500, ErrorMessage = "تعداد باید بین ۱ تا ۵۰۰ شاخه باشد.")]
        public int Quantity { get; set; } = 1;

        public string BottomRebarCode { get; set; } = "REBAR-10";
        public string TopRebarCode { get; set; } = "REBAR-10";
        public string ZigzagCode { get; set; } = "ZIGZAG-DOUBLE-4.5";
        public string HeelCode { get; set; } = string.Empty;
        public string Reinforcement1Code { get; set; } = string.Empty;
        public int Reinforcement1Percent { get; set; }
        public string Reinforcement2Code { get; set; } = string.Empty;
        public int Reinforcement2Percent { get; set; }
        public string TrussHeightCode { get; set; } = "TRUSS-HEIGHT-25";
    }
}
