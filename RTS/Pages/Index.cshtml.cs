using Microsoft.AspNetCore.Mvc.RazorPages;
using Services.Common.Menu;
using Services.Content;
using Web.Common.Extensions;

namespace RTS.Pages;

public class IndexModel(IMenuService menuService, IRtsCmsService cmsService) : PageModel
{
    public IReadOnlyList<MenuItemViewModel> PublicMenu { get; private set; } = [];
    public bool HasPublishedArticles { get; private set; }
    public bool HasPublishedGalleryItems { get; private set; }

    public void OnGet()
    {
        ViewData["Title"] = "منتورینگ کارخانه تیرچه و سیستم‌سازی";
        ViewData["SeoTitle"] = "منتورینگ کارخانه تیرچه و سیستم‌سازی | جمال رحیمی";
        ViewData["MetaDescription"] = "جمال رحیمی، مدیر صنعتی و منتور کارخانه‌های تیرچه؛ همراهی برای استانداردسازی تولید، سیستم‌سازی مدیریت و رشد سودآور. ارزیابی کارخانه را شروع کنید.";
        ViewData["CanonicalUrl"] = "https://jamalrahimi.com/";
        ViewData["PreloadImage"] = "/Image/jamalrahimi.webp?v=1";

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
                new() { Key = "about", Title = "درباره من", Url = "/about", SortOrder = 20 },
                new() { Key = "services", Title = "خدمات منتورینگ", Url = "/services", SortOrder = 30 },
                new() { Key = "price", Title = "قیمت تیرچه", Url = "/price", SortOrder = 40 },
                new() { Key = "assessment", Title = "ارزیابی کارخانه", Url = "/assessment", SortOrder = 50 },
                new() { Key = "contact", Title = "مشاوره", Url = "/contact", SortOrder = 55 },
                new() { Key = "articles", Title = "مقالات", Url = "/articles", SortOrder = 56 },
                new() { Key = "seminars", Title = "سمینارها", Url = "/seminars", SortOrder = 60 },
                new() { Key = "gallery", Title = "گالری", Url = "/gallery", SortOrder = 70 }
            };
        }
        try
        {
            HasPublishedArticles = cmsService.HasPublishedArticles();
            HasPublishedGalleryItems = cmsService.HasPublishedGalleryItems();
        }
        catch
        {
            // The public page remains usable during database provisioning.
        }
        PublicMenu = PublicMenu.Where(item =>
            (item.Url != "/articles" || HasPublishedArticles) &&
            (item.Url != "/gallery" || HasPublishedGalleryItems)).ToList();
    }
}
