using Microsoft.AspNetCore.Mvc.RazorPages;
using Services.Common.Security;

namespace RTS.Pages.App;

public class SecurityModel(IGetSecurityDashboard getSecurityDashboard) : RtsPermissionPageModel
{
    protected override string RequiredPermission => "rts.security.view";
    public SecurityDashboardData Security { get; private set; } = new();

    public void OnGet()
    {
        Security = getSecurityDashboard.Respond();
    }
}
