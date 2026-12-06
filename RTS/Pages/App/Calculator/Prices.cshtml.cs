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
    public IFormFile? RateCsv { get; set; }

    public IReadOnlyList<PricingRate> CurrentRates { get; private set; } = [];

    public void OnGet() => LoadData();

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
                : $"نرخ {count} مشخصه به‌روزرسانی شد؛ تاریخچهٔ نرخ‌ها جداگانه در پنل قابل مشاهده است.";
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
        var latestRates = pricingService.GetLatestRateSet()
            .Where(rate => string.IsNullOrWhiteSpace(rate.City) && IsCalculatorRate(rate.Kind))
            .ToList();
        var latestKeys = latestRates.Select(rate => $"{rate.Kind}|{rate.SpecificationCode}")
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        latestRates.AddRange(StarterSpecifications().Where(rate =>
            !latestKeys.Contains($"{rate.Kind}|{rate.SpecificationCode}")));
        var csv = new StringBuilder();
        csv.AppendLine("Kind;SpecificationCode;Title;Unit;Amount;Currency");

        foreach (var rate in latestRates)
        {
            AppendCsvRate(csv, rate);
        }

        var content = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(csv.ToString())).ToArray();
        return File(content, "text/csv; charset=utf-8", "rts-tirche-rates.csv");
    }

    public string KindTitle(PricingComponentKind kind)
    {
        var member = typeof(PricingComponentKind).GetMember(kind.ToString()).FirstOrDefault();
        return member?.GetCustomAttributes(typeof(DisplayAttribute), false)
                   .OfType<DisplayAttribute>()
                   .FirstOrDefault()?.GetName() ?? kind.ToString();
    }

    public static bool IsCalculatorRate(PricingComponentKind kind) => kind is
        PricingComponentKind.TircheRebarOption or
        PricingComponentKind.ZigzagWirePerKilogram or
        PricingComponentKind.TircheHeelOption;

    private void LoadData()
    {
        CurrentRates = Enum.GetValues<PricingComponentKind>()
            .Where(IsCalculatorRate)
            .SelectMany(kind => pricingService.GetRateOptions(kind))
            .OrderBy(item => item.Kind)
            .ThenBy(item => item.Title)
            .ToList();
    }

    private async Task<IReadOnlyCollection<PricingRate>> ParseRateCsvAsync(IFormFile upload, CancellationToken cancellationToken)
    {
        using var reader = new StreamReader(upload.OpenReadStream(), Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
        var rates = new List<PricingRate>();
        var lineNumber = 0;
        var format = 0;
        var legacyCityColumn = false;

        while (await reader.ReadLineAsync(cancellationToken) is { } sourceLine)
        {
            lineNumber++;
            if (string.IsNullOrWhiteSpace(sourceLine) || sourceLine.TrimStart().StartsWith('#'))
                continue;

            var fields = ParseSemicolonLine(sourceLine);
            if (fields[0].Equals("Kind", StringComparison.OrdinalIgnoreCase))
            {
                legacyCityColumn = fields.Count >= 7 && fields[6].Equals("City", StringComparison.OrdinalIgnoreCase);
                continue;
            }

            if (format == 0)
                format = fields.Count is 3 or 4 or 6 or 10 ? fields.Count : -1;
            if (format == -1 || fields.Count != format)
                throw new InvalidDataException($"ردیف {lineNumber}: تعداد ستون‌ها با قالب فایل هماهنگ نیست.");
            if (rates.Count >= 500)
                throw new InvalidDataException("فایل نمی‌تواند بیشتر از ۵۰۰ نرخ داشته باشد.");

            if (!TryParseKind(fields[0], out var kind) || !IsCalculatorRate(kind))
                throw new InvalidDataException($"ردیف {lineNumber}: فقط نرخ میلگرد، زیگزاگ و پاشنه را در این فایل وارد کنید.");

            var amountIndex = format is 6 or 10 ? 4 : 2;
            var amountText = NormalizeDigits(fields[amountIndex]).Replace(",", string.Empty).Replace("٬", string.Empty);
            if (!decimal.TryParse(amountText, NumberStyles.Number, CultureInfo.InvariantCulture, out var amount) || amount <= 0)
                throw new InvalidDataException($"ردیف {lineNumber}: مبلغ باید یک عدد بزرگ‌تر از صفر باشد.");

            var fullFormat = format is 6 or 10;
            var hasLegacyCity = format == 10 && legacyCityColumn;
            var city = format == 4 ? fields[3] : hasLegacyCity ? fields[6] : string.Empty;
            if (!string.IsNullOrWhiteSpace(city))
                throw new InvalidDataException($"ردیف {lineNumber}: نرخ‌ها برای فروش سراسری ثبت می‌شوند؛ ستون شهر را خالی بگذارید.");

            var validFrom = DateOnly.FromDateTime(DateTime.UtcNow);
            if (format == 10 && !string.IsNullOrWhiteSpace(fields[7]) &&
                !DateOnly.TryParseExact(NormalizeDigits(fields[7]), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out validFrom))
                throw new InvalidDataException($"ردیف {lineNumber}: تاریخ باید با قالب YYYY-MM-DD باشد.");

            rates.Add(new PricingRate
            {
                Kind = kind,
                SpecificationCode = fields[1],
                Title = fullFormat ? fields[2] : string.Empty,
                Unit = fullFormat && !hasLegacyCity
                    ? fields[3]
                    : kind == PricingComponentKind.ZigzagWirePerKilogram ? "تومان/کیلوگرم" : string.Empty,
                Amount = amount,
                Currency = fullFormat ? fields[5] : string.Empty,
                City = string.Empty,
                ValidFrom = validFrom,
                Source = format == 10 && !hasLegacyCity ? fields[8] : string.Empty,
                Notes = format == 10 && !hasLegacyCity ? fields[9] : string.Empty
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

    private static void AppendCsvRate(StringBuilder csv, PricingRate rate)
    {
        csv.AppendLine(string.Join(';', Csv(rate.Kind.ToString()), Csv(rate.SpecificationCode), Csv(rate.Title),
            Csv(rate.Unit), rate.Amount.ToString(CultureInfo.InvariantCulture), Csv(rate.Currency)));
    }

    private static IReadOnlyList<PricingRate> StarterSpecifications() =>
    [
        Starter(PricingComponentKind.TircheRebarOption, "REBAR-08", "میلگرد A36 سایز ۸", 55350m, "تومان/متر"),
        Starter(PricingComponentKind.TircheRebarOption, "REBAR-10", "میلگرد A36 سایز ۱۰", 83500m, "تومان/متر"),
        Starter(PricingComponentKind.TircheRebarOption, "REBAR-12", "میلگرد A36 سایز ۱۲", 120150m, "تومان/متر"),
        Starter(PricingComponentKind.TircheRebarOption, "REBAR-14", "میلگرد A36 سایز ۱۴", 157400m, "تومان/متر"),
        Starter(PricingComponentKind.TircheRebarOption, "REBAR-16", "میلگرد A36 سایز ۱۶", 206400m, "تومان/متر"),
        Starter(PricingComponentKind.ZigzagWirePerKilogram, "ZIGZAG-WIRE", "قیمت سیم زیگزاگ", 148000m, "تومان/کیلوگرم"),
        Starter(PricingComponentKind.TircheHeelOption, "HEEL-14", "پاشنه ۱۴ سانتی‌متر", 60000m, "تومان/متر"),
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
        Source = "وب‌سایت قدیمی جمال رحیمی‌پور"
    };
}
