using Entities.Seminars;
using Microsoft.AspNetCore.Mvc;
using Services.Seminars;

namespace RTS.Pages.Public;

public sealed class SeminarsModel(IRtsSeminarService seminarService) : PublicPageModel
{
    public IReadOnlyList<SeminarEvent> Seminars { get; private set; } = [];

    public IActionResult OnGet()
    {
        Seminars = seminarService.GetPublicSeminars();
        ViewData["Title"] = "سمینار و آموزش تیرچه صنعتی";
        ViewData["SeoTitle"] = "سمینار تیرچه صنعتی و آموزش مدیران کارخانه | RTS";
        ViewData["MetaDescription"] = "موضوع‌ها و رویدادهای RTS برای مدیران کارخانه‌های تیرچه: استانداردسازی، مدیریت تولید، کنترل کیفیت، سیستم‌سازی و سودآوری.";
        ViewData["CanonicalUrl"] = "https://jamalrahimi.com/seminars";
        return Page();
    }

    public bool CanRegister(SeminarEvent seminarEvent) => seminarService.CanRegister(seminarEvent);
    public static string LocalDate(DateTime utc) => Infrastructure.RtsIranTime.ToTehran(utc).ToString("yyyy/MM/dd HH:mm");
}
