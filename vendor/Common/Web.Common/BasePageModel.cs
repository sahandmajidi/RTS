using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Web.Common;

public class BasePageModel : PageModel
{
    public BasePageModel()
    {
    }

    [TempData] public string ErrorMessage { get; set; } = string.Empty;
    [TempData] public string SuccessMessage { get; set; } = string.Empty;
}
