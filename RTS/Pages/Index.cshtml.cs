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
                new() { Key = "services", Title = "خدمات منتوری", Url = "/services", SortOrder = 30 },
                new() { Key = "price", Title = "محاسبه قیمت تیرچه", Url = "/price", SortOrder = 40 },
                new() { Key = "assessment", Title = "ارزیابی کارخانه", Url = "/assessment", SortOrder = 50 },
                new() { Key = "seminars", Title = "سمینارها", Url = "/seminars", SortOrder = 60 },
                new() { Key = "gallery", Title = "گالری", Url = "/gallery", SortOrder = 70 }
            };
        }
    }
}
