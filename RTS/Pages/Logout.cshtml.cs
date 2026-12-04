using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Web.Common.Sessions;

namespace RTS.Pages;

public class LogoutModel(ICookieService cookieService) : PageModel
{
    public IActionResult OnGet()
    {
        cookieService.Remove();
        return RedirectToPage("/Index");
    }

    public IActionResult OnPost() => OnGet();
}
