using System.Text.RegularExpressions;
using Entities.Pricing;
using Microsoft.AspNetCore.Mvc;
using Services.Pricing;

namespace RTS.Pages.App.Calculator;

public sealed class ZigzagsModel(IRtsPricingService pricingService) : RtsPermissionPageModel
{
    protected override string RequiredPermission => "rts.pricing.manage";

    [BindProperty]
    public List<ZigzagInput> Specifications { get; set; } = [];

    public IActionResult OnGet()
    {
        LoadData();
        return Page();
    }

    public IActionResult OnPostSave()
    {
        ValidateSpecifications();
        if (!ModelState.IsValid)
            return Page();

        try
        {
            pricingService.SaveZigzagSpecifications(Specifications
                .Where(item => !string.IsNullOrWhiteSpace(item.Code))
                .Select(item => new TircheZigzagSpecification
                {
                    Id = item.Id,
                    Code = item.Code,
                    Title = item.Title,
                    KilogramsPerTirche = item.KilogramsPerTirche,
                    IsEnabled = item.IsEnabled
                })
                .ToArray());
            TempData["SuccessMessage"] = "نوع‌ها و وزن مصرفی زیگزاگ ذخیره شدند.";
            return RedirectToPage();
        }
        catch (InvalidOperationException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            return Page();
        }
    }

    private void LoadData()
    {
        var stored = pricingService.GetZigzagSpecifications();
        if (stored.Count > 0)
        {
            Specifications = stored.Select(item => new ZigzagInput
            {
                Id = item.Id,
                Code = item.Code,
                Title = item.Title,
                KilogramsPerTirche = item.KilogramsPerTirche,
                IsEnabled = item.IsEnabled
            }).ToList();
        }
        else
        {
            Specifications =
            [
                new() { Code = "ZIGZAG-DOUBLE-4", Title = "زیگزاگ دوبل ۴", KilogramsPerTirche = 0.57m },
                new() { Code = "ZIGZAG-DOUBLE-4.3", Title = "زیگزاگ دوبل ۴٫۳", KilogramsPerTirche = 0.66m },
                new() { Code = "ZIGZAG-DOUBLE-4.5", Title = "زیگزاگ دوبل ۴٫۵", KilogramsPerTirche = 0.73m },
                new() { Code = "ZIGZAG-DOUBLE-4.7", Title = "زیگزاگ دوبل ۴٫۷", KilogramsPerTirche = 0.79m },
                new() { Code = "ZIGZAG-DOUBLE-5", Title = "زیگزاگ دوبل ۵", KilogramsPerTirche = 0.9m },
                new() { Code = "ZIGZAG-DOUBLE-5.2", Title = "زیگزاگ دوبل ۵٫۲", KilogramsPerTirche = 1m },
                new() { Code = "ZIGZAG-DOUBLE-5.5", Title = "زیگزاگ دوبل ۵٫۵", KilogramsPerTirche = 1.1m },
                new() { Code = "ZIGZAG-DOUBLE-6", Title = "زیگزاگ دوبل ۶", KilogramsPerTirche = 1.3m, IsEnabled = false }
            ];
        }

        while (Specifications.Count < 6)
            Specifications.Add(new ZigzagInput());
    }

    private void ValidateSpecifications()
    {
        if (Specifications.Count > 50)
            ModelState.AddModelError(string.Empty, "در هر بار حداکثر ۵۰ نوع زیگزاگ ذخیره می‌شود.");

        var codes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        for (var index = 0; index < Specifications.Count; index++)
        {
            var item = Specifications[index];
            item.Code = (item.Code ?? string.Empty).Trim().ToUpperInvariant();
            item.Title = (item.Title ?? string.Empty).Trim();
            var hasAnyValue = item.Code.Length > 0 || item.Title.Length > 0 || item.KilogramsPerTirche.HasValue;
            if (!hasAnyValue)
                continue;

            if (item.Code.Length == 0)
                ModelState.AddModelError($"Specifications[{index}].Code", "کد نوع زیگزاگ را وارد کنید.");
            else if (!Regex.IsMatch(item.Code, "^[A-Z0-9][A-Z0-9._-]*$", RegexOptions.CultureInvariant))
                ModelState.AddModelError($"Specifications[{index}].Code", "کد فقط می‌تواند شامل حروف انگلیسی، عدد، نقطه، خط تیره و زیرخط باشد.");
            else if (!codes.Add(item.Code))
                ModelState.AddModelError($"Specifications[{index}].Code", "کد این نوع تکراری است.");

            if (item.Title.Length == 0)
                ModelState.AddModelError($"Specifications[{index}].Title", "عنوان نوع زیگزاگ را وارد کنید.");
            if (item.KilogramsPerTirche is <= 0)
                ModelState.AddModelError($"Specifications[{index}].KilogramsPerTirche", "وزن مصرفی باید خالی یا بزرگ‌تر از صفر باشد.");
        }
    }

    public sealed class ZigzagInput
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public decimal? KilogramsPerTirche { get; set; }
        public bool IsEnabled { get; set; } = true;
    }
}
