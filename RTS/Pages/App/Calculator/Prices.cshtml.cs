using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text;
using Entities.Pricing;
using Microsoft.AspNetCore.Mvc;
using Services.Pricing;
using Web.Common.Extensions;

namespace RTS.Pages.App.Calculator;

[RequestSizeLimit(3 * 1024 * 1024)]
[RequestFormLimits(MultipartBodyLengthLimit = 3 * 1024 * 1024)]
public sealed class PricesModel(IRtsPricingService pricingService) : RtsPermissionPageModel
{
    protected override string RequiredPermission => "rts.pricing.manage";

    [BindProperty]
    public PricingRate Rate { get; set; } = new()
    {
        ValidFrom = DateOnly.FromDateTime(DateTime.UtcNow),
        Currency = "تومان"
    };

    [BindProperty]
    public IFormFile? RateCsv { get; set; }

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

    public async Task<IActionResult> OnPostImportCsvAsync(CancellationToken cancellationToken)
    {
        if (RateCsv is null || RateCsv.Length == 0)
            ModelState.AddModelError(nameof(RateCsv), "فایل CSV نرخ‌ها را انتخاب کنید.");
        else if (RateCsv.Length > 2 * 1024 * 1024)
            ModelState.AddModelError(nameof(RateCsv), "حجم فایل نباید بیشتر از ۲ مگابایت باشد.");

        if (!ModelState.IsValid)
        {
            LoadData();
            return Page();
        }

        try
        {
            var rates = await ParseRateCsvAsync(RateCsv!, cancellationToken);
            var actor = HttpContext.GetActor();
            var count = await pricingService.ImportRatesAsync(rates, actor?.FullName ?? "پنل مدیریت");
            TempData["SuccessMessage"] = count == 0
                ? "نرخ‌های فایل با مقادیر فعلی یکسان بودند و نسخهٔ تازه‌ای ساخته نشد."
                : $"نرخ {count} مشخصه به‌روزرسانی شد؛ نسخه‌های قبلی در تاریخچه باقی ماندند.";
            return RedirectToPage();
        }
        catch (InvalidDataException exception)
        {
            ModelState.AddModelError(nameof(RateCsv), exception.Message);
            LoadData();
            return Page();
        }
        catch (InvalidOperationException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            LoadData();
            return Page();
        }
    }

    public IActionResult OnGetDownloadTemplate()
    {
        var latestRates = pricingService.GetLatestRateSet();

        var csv = new StringBuilder();
        csv.AppendLine("Kind;SpecificationCode;Title;Unit;Amount;Currency;City;ValidFrom;Source;Notes");
        if (latestRates.Count > 0)
        {
            foreach (var rate in latestRates)
            {
                csv.AppendLine(string.Join(';', Csv(rate.Kind.ToString()), Csv(rate.SpecificationCode), Csv(rate.Title),
                    Csv(rate.Unit), Csv(rate.Amount.ToString(CultureInfo.InvariantCulture)), Csv(rate.Currency),
                    Csv(rate.City), DateOnly.FromDateTime(DateTime.UtcNow).ToString("yyyy-MM-dd"), Csv(rate.Source), Csv(rate.Notes)));
            }
        }
        else
        {
            foreach (var row in StarterSpecifications())
                csv.AppendLine(string.Join(';', Csv(row.Kind.ToString()), Csv(row.Code), Csv(row.Title), Csv("تومان/متر"),
                    row.Amount.ToString(CultureInfo.InvariantCulture), Csv("تومان"), string.Empty,
                    DateOnly.FromDateTime(DateTime.UtcNow).ToString("yyyy-MM-dd"), Csv("وب‌سایت قدیمی جمال رحیمی‌پور"), string.Empty));
        }

        var content = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(csv.ToString())).ToArray();
        return File(content, "text/csv; charset=utf-8", "rts-pricing-rates.csv");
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

    private async Task<IReadOnlyCollection<PricingRate>> ParseRateCsvAsync(IFormFile upload, CancellationToken cancellationToken)
    {
        using var reader = new StreamReader(upload.OpenReadStream(), Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
        var rates = new List<PricingRate>();
        var lineNumber = 0;
        var format = 0;
        while (await reader.ReadLineAsync(cancellationToken) is { } sourceLine)
        {
            lineNumber++;
            if (string.IsNullOrWhiteSpace(sourceLine) || sourceLine.TrimStart().StartsWith('#'))
                continue;

            var fields = ParseSemicolonLine(sourceLine);
            if (fields[0].Equals("Kind", StringComparison.OrdinalIgnoreCase))
                continue;

            if (format == 0)
                format = fields.Count == 4 ? 4 : 10;
            if (fields.Count != format)
                throw new InvalidDataException($"ردیف {lineNumber}: تعداد ستون‌ها با قالب فایل هماهنگ نیست.");
            if (rates.Count >= 500)
                throw new InvalidDataException("فایل نمی‌تواند بیشتر از ۵۰۰ نرخ داشته باشد.");

            if (!TryParseKind(fields[0], out var kind))
                throw new InvalidDataException($"ردیف {lineNumber}: مقدار Kind معتبر نیست. از نام انگلیسی enum در فایل نمونه استفاده کنید.");
            var amountIndex = format == 4 ? 2 : 4;
            var amountText = NormalizeDigits(fields[amountIndex]).Replace(",", string.Empty).Replace("٬", string.Empty);
            if (!decimal.TryParse(amountText, NumberStyles.Number, CultureInfo.InvariantCulture, out var amount) || amount <= 0)
                throw new InvalidDataException($"ردیف {lineNumber}: مبلغ باید یک عدد بزرگ‌تر از صفر باشد.");

            var codeIndex = 1;
            var cityIndex = format == 4 ? 3 : 6;
            var title = format == 10 ? fields[2] : string.Empty;
            var unit = format == 10 ? fields[3] : string.Empty;
            var currency = format == 10 ? fields[5] : string.Empty;
            var validFrom = DateOnly.FromDateTime(DateTime.UtcNow);
            if (format == 10 && !string.IsNullOrWhiteSpace(fields[7]) &&
                !DateOnly.TryParseExact(NormalizeDigits(fields[7]), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out validFrom))
                throw new InvalidDataException($"ردیف {lineNumber}: تاریخ باید با قالب YYYY-MM-DD باشد.");

            rates.Add(new PricingRate
            {
                Kind = kind,
                SpecificationCode = fields[codeIndex],
                Title = title,
                Unit = unit,
                Amount = amount,
                Currency = currency,
                City = fields[cityIndex],
                ValidFrom = validFrom,
                Source = format == 10 ? fields[8] : string.Empty,
                Notes = format == 10 ? fields[9] : string.Empty
            });
        }

        if (rates.Count == 0)
            throw new InvalidDataException("هیچ ردیف نرخ معتبری در فایل پیدا نشد.");

        return rates;
    }

    private bool TryParseKind(string value, out PricingComponentKind kind)
    {
        if (Enum.TryParse(value.Trim(), true, out kind) && Enum.IsDefined(kind))
            return true;

        var match = Enum.GetValues<PricingComponentKind>()
            .FirstOrDefault(candidate => KindTitle(candidate).Equals(value.Trim(), StringComparison.OrdinalIgnoreCase));
        if (Enum.IsDefined(match))
        {
            kind = match;
            return true;
        }

        kind = default;
        return false;
    }

    private static List<string> ParseSemicolonLine(string line)
    {
        var fields = new List<string>();
        var field = new StringBuilder();
        var inQuotes = false;
        for (var index = 0; index < line.Length; index++)
        {
            var character = line[index];
            if (character == '"' && inQuotes && index + 1 < line.Length && line[index + 1] == '"')
            {
                field.Append('"');
                index++;
            }
            else if (character == '"')
            {
                inQuotes = !inQuotes;
            }
            else if (character == ';' && !inQuotes)
            {
                fields.Add(field.ToString().Trim());
                field.Clear();
            }
            else
            {
                field.Append(character);
            }
        }

        if (inQuotes)
            throw new InvalidDataException("یک فیلد متنی با کوتیشن بسته نشده است.");

        fields.Add(field.ToString().Trim());
        return fields;
    }

    private static string NormalizeDigits(string value)
    {
        var result = new StringBuilder(value.Length);
        foreach (var character in value)
        {
            if (character is >= '۰' and <= '۹') result.Append((char)('0' + character - '۰'));
            else if (character is >= '٠' and <= '٩') result.Append((char)('0' + character - '٠'));
            else if (character == '٫') result.Append('.');
            else result.Append(character);
        }

        return result.ToString();
    }

    private static string Csv(string value) => $"\"{value.Replace("\"", "\"\"")}\"";

    private static IReadOnlyList<(PricingComponentKind Kind, string Code, string Title, decimal Amount)> StarterSpecifications() =>
    [
        (PricingComponentKind.TircheRebarOption, "REBAR-08", "میلگرد A36 سایز ۸", 55350m),
        (PricingComponentKind.TircheRebarOption, "REBAR-10", "میلگرد A36 سایز ۱۰", 83500m),
        (PricingComponentKind.TircheRebarOption, "REBAR-12", "میلگرد A36 سایز ۱۲", 120150m),
        (PricingComponentKind.TircheRebarOption, "REBAR-14", "میلگرد A36 سایز ۱۴", 157400m),
        (PricingComponentKind.TircheRebarOption, "REBAR-16", "میلگرد A36 سایز ۱۶", 206400m),
        (PricingComponentKind.TircheZigzagOption, "ZIGZAG-DOUBLE-4", "زیگزاگ دوبل ۴", 83800m),
        (PricingComponentKind.TircheZigzagOption, "ZIGZAG-DOUBLE-4.3", "زیگزاگ دوبل ۴٫۳", 97000m),
        (PricingComponentKind.TircheZigzagOption, "ZIGZAG-DOUBLE-4.5", "زیگزاگ دوبل ۴٫۵", 107300m),
        (PricingComponentKind.TircheZigzagOption, "ZIGZAG-DOUBLE-4.7", "زیگزاگ دوبل ۴٫۷", 116150m),
        (PricingComponentKind.TircheZigzagOption, "ZIGZAG-DOUBLE-5", "زیگزاگ دوبل ۵", 132300m),
        (PricingComponentKind.TircheZigzagOption, "ZIGZAG-DOUBLE-5.2", "زیگزاگ دوبل ۵٫۲", 147000m),
        (PricingComponentKind.TircheZigzagOption, "ZIGZAG-DOUBLE-5.5", "زیگزاگ دوبل ۵٫۵", 161700m),
        (PricingComponentKind.TircheHeelOption, "HEEL-14", "پاشنه ۱۴ سانتی‌متر", 70000m),
        (PricingComponentKind.TircheHeelOption, "HEEL-12", "پاشنه ۱۲ سانتی‌متر", 60000m)
    ];
}
