using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Services.Common.Menu;

namespace RTS.Pages;

public class IndexModel(IMenuService menuService) : PageModel
{
    public IReadOnlyList<MenuItemViewModel> PublicMenu { get; private set; } = [];

    public void OnGet()
    {
        try
        {
            PublicMenu = menuService.GetMenu("rts", "public");
        }
        catch
        {
            // The homepage remains renderable while the menu migration is being applied.
        }
    }
}
