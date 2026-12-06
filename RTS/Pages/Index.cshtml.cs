using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Services.Common.Menu;
using Web.Common.Extensions;

namespace RTS.Pages;

public class IndexModel(IMenuService menuService) : PageModel
{
    public IReadOnlyList<MenuItemViewModel> PublicMenu { get; private set; } = [];

    public void OnGet()
    {
        ViewData["Title"] = "منتورینگ کارخانه تیرچه و سیستم‌سازی";
        ViewData["SeoTitle"] = "منتورینگ کارخانه تیرچه و سیستم‌سازی | جمال رحیمی‌پور";
        ViewData["MetaDescription"] = "جمال رحیمی‌پور، مدیر صنعتی و منتور کارخانه‌های تیرچه؛ همراهی برای استانداردسازی تولید، سیستم‌سازی مدیریت و رشد سودآور. ارزیابی کارخانه را شروع کنید.";
        ViewData["CanonicalUrl"] = "https://jamalrahimi.com/";

        try
        {
            PublicMenu = menuService.GetMenu("rts", "public", HttpContext.GetActor());
        }
        catch
        {
            // The homepage remains renderable while the menu migration is being applied.
        }

        if (PublicMenu.Count == 0)
        {
            PublicMenu = new List<MenuItemViewModel>
            {
                new() { Key = "home", Title = "خانه", Url = "/", SortOrder = 10 },
                new() { Key = "about", Title = "درباره جمال رحیمی‌پور", Url = "/about", SortOrder = 20 },
                new() { Key = "services", Title = "خدمات منتورینگ", Url = "/services", SortOrder = 30 },
                new() { Key = "price", Title = "محاسبه قیمت تیرچه", Url = "/price", SortOrder = 40 },
                new() { Key = "assessment", Title = "ارزیابی کارخانه", Url = "/assessment", SortOrder = 50 },
                new() { Key = "contact", Title = "درخواست مشاوره", Url = "/contact", SortOrder = 55 },
                new() { Key = "articles", Title = "مقالات صنعت تیرچه", Url = "/articles", SortOrder = 56 },
                new() { Key = "seminars", Title = "سمینارها", Url = "/seminars", SortOrder = 60 },
                new() { Key = "gallery", Title = "گالری", Url = "/gallery", SortOrder = 70 }
            };
        }
    }
}
