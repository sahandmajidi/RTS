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
    public IReadOnlyList<SelectListItem> BottomRebarOptions { get; private set; } = [];
    public IReadOnlyList<SelectListItem> TopRebarOptions { get; private set; } = [];
    public IReadOnlyList<SelectListItem> ZigzagOptions { get; private set; } = [];
    public IReadOnlyList<SelectListItem> HeelOptions { get; private set; } = [];
    public IReadOnlyList<SelectListItem> ReinforcementOptions { get; private set; } = [];
    public bool HasFormulaRateOptions => BottomRebarOptions.Count > 0 && ZigzagOptions.Count > 0 && HeelOptions.Count > 0;
    public IReadOnlyList<SelectListItem> ReinforcementPercentOptions { get; } = new List<SelectListItem>
    {
        new("انتخاب درصد", "0"), new("۵۵٪", "55"), new("۶۰٪", "60"), new("۷۰٪", "70"),
        new("۸۰٪", "80"), new("۹۰٪", "90"), new("۱۰۰٪", "100")
    };
    public IReadOnlyList<SelectListItem> TrussHeightOptions { get; } = new List<SelectListItem>
    {
        new("۲۰ سانتی‌متر", "0.25"), new("۲۵ سانتی‌متر", "0.25"),
        new("۳۰ سانتی‌متر", "0.30"), new("۳۵ سانتی‌متر", "0.35")
    };
    public PriceCalculation? Calculation { get; private set; }
    public string? LookupMessage { get; private set; }
    public List<SelectListItem> ProductOptions => Products.Select(item => new SelectListItem
    {
        Value = item.Id.ToString(),
        Text = item.Title
    }).ToList();

    public IActionResult OnGet(string? trackingCode)
    {
        LoadPageData();
        SetSeoMetadata();

        if (!string.IsNullOrWhiteSpace(trackingCode))
        {
            ViewData["Robots"] = "noindex,nofollow";
            Calculation = pricingService.GetCalculation(trackingCode.Trim().ToUpperInvariant());
            if (Calculation is null)
                LookupMessage = "محاسبه‌ای با این کد پیگیری پیدا نشد.";
        }

        return Page();
    }

    public IActionResult OnPostCalculate()
    {
        LoadPageData();
        SetSeoMetadata();

        if (Input.Mode == PriceCalculationMode.TircheFormula)
        {
            if (string.IsNullOrWhiteSpace(Input.BottomRebarCode))
                ModelState.AddModelError("Input.BottomRebarCode", "میلگرد پایین را انتخاب کنید.");
            if (string.IsNullOrWhiteSpace(Input.TopRebarCode))
                ModelState.AddModelError("Input.TopRebarCode", "میلگرد بالا را انتخاب کنید.");
            if (string.IsNullOrWhiteSpace(Input.ZigzagCode))
                ModelState.AddModelError("Input.ZigzagCode", "زیگزاگ را انتخاب کنید.");
            if (string.IsNullOrWhiteSpace(Input.HeelCode))
                ModelState.AddModelError("Input.HeelCode", "عرض پاشنه را انتخاب کنید.");
            if (Input.TrussHeightFactor is not (0.25m or 0.30m or 0.35m))
                ModelState.AddModelError("Input.TrussHeightFactor", "ارتفاع خرپا را انتخاب کنید.");
            if ((!string.IsNullOrWhiteSpace(Input.Reinforcement1Code) && Input.Reinforcement1Percent is not (55 or 60 or 70 or 80 or 90 or 100)) ||
                (string.IsNullOrWhiteSpace(Input.Reinforcement1Code) && Input.Reinforcement1Percent != 0))
                ModelState.AddModelError("Input.Reinforcement1Percent", "درصد تقویت اول را متناسب با گزینهٔ انتخابی تعیین کنید.");
            if ((!string.IsNullOrWhiteSpace(Input.Reinforcement2Code) && Input.Reinforcement2Percent is not (55 or 60 or 70 or 80 or 90 or 100)) ||
                (string.IsNullOrWhiteSpace(Input.Reinforcement2Code) && Input.Reinforcement2Percent != 0))
                ModelState.AddModelError("Input.Reinforcement2Percent", "درصد تقویت دوم را متناسب با گزینهٔ انتخابی تعیین کنید.");
        }

        if (!ModelState.IsValid)
            return Page();

        var outcome = pricingService.Calculate(new PriceCalculationRequest(
            Input.Mode,
            Input.ProductId,
            Input.LengthMeters,
            Input.Quantity,
            Input.City,
            Input.BottomRebarCode,
            Input.TopRebarCode,
            Input.ZigzagCode,
            Input.HeelCode,
            Input.Reinforcement1Code,
            Input.Reinforcement1Percent,
            Input.Reinforcement2Code,
            Input.Reinforcement2Percent,
            Input.TrussHeightFactor));

        if (!outcome.Succeeded)
        {
            ModelState.AddModelError(string.Empty, outcome.Error ?? "محاسبه انجام نشد.");
            return Page();
        }

        return RedirectToPage(new { trackingCode = outcome.Calculation!.TrackingCode });
    }

    private void LoadPageData()
    {
        Products = pricingService.GetEnabledProducts();
        if (Input.ProductId == 0 && Products.Count == 1)
            Input.ProductId = Products[0].Id;
        BottomRebarOptions = Options(PricingComponentKind.TircheRebarOption);
        TopRebarOptions = Options(PricingComponentKind.TircheRebarOption);
        ReinforcementOptions = Options(PricingComponentKind.TircheRebarOption);
        ZigzagOptions = Options(PricingComponentKind.TircheZigzagOption);
        HeelOptions = Options(PricingComponentKind.TircheHeelOption);
    }

    private IReadOnlyList<SelectListItem> Options(PricingComponentKind kind) => pricingService
        .GetRateOptions(kind, Input.City)
        .Select(item => new SelectListItem
        {
            Value = item.SpecificationCode,
            Text = item.Title
        })
        .ToList();

    private void SetSeoMetadata()
    {
        ViewData["Title"] = "محاسبه قیمت تیرچه";
        ViewData["SeoTitle"] = "محاسبه قیمت تیرچه | برآورد بهای تولید و خرید";
        ViewData["MetaDescription"] = "قیمت هر متر، هر شاخه و کل سفارش تیرچه را با نرخ روز میلگرد، زیگزاگ، عرض پاشنه، ارتفاع خرپا و تقویت‌ها برآورد کنید.";
        ViewData["CanonicalUrl"] = "https://jamalrahimi.com/price";
    }

    public sealed class CalculatorInput
    {
        [EnumDataType(typeof(PriceCalculationMode))]
        public PriceCalculationMode Mode { get; set; } = PriceCalculationMode.TircheFormula;

        [Range(1, int.MaxValue, ErrorMessage = "یک محصول را انتخاب کنید.")]
        public int ProductId { get; set; }

        [Range(typeof(decimal), "0.01", "1000", ErrorMessage = "طول هر تیرچه باید بیشتر از صفر باشد.")]
        public decimal LengthMeters { get; set; }

        [Range(1, 100000, ErrorMessage = "تعداد باید بین ۱ تا ۱۰۰٬۰۰۰ باشد.")]
        public int Quantity { get; set; }

        [StringLength(100)]
        public string City { get; set; } = string.Empty;

        public string BottomRebarCode { get; set; } = string.Empty;
        public string TopRebarCode { get; set; } = string.Empty;
        public string ZigzagCode { get; set; } = string.Empty;
        public string HeelCode { get; set; } = string.Empty;
        public string Reinforcement1Code { get; set; } = string.Empty;
        public int Reinforcement1Percent { get; set; }
        public string Reinforcement2Code { get; set; } = string.Empty;
        public int Reinforcement2Percent { get; set; }
        public decimal TrussHeightFactor { get; set; } = 0.25m;
    }
}
