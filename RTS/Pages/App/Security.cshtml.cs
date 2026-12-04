using Microsoft.AspNetCore.Mvc.RazorPages;
using Services.Common.Security;
using Web.Common;

namespace RTS.Pages.App;

public class SecurityModel(IGetSecurityDashboard getSecurityDashboard) : SysAdminPageModel
{
    public SecurityDashboardData Security { get; private set; } = new();

    public void OnGet()
    {
        Security = getSecurityDashboard.Respond();
    }
}
