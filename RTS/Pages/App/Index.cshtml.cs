using Entities.Common;
using Entities.Common.Security;
using Entities.Common.Users;
using Microsoft.AspNetCore.Mvc;
using Services.Common.Security;
using Services.Common.Users;
using Web.Common;
using Web.Common.Extensions;

namespace RTS.Pages.App;

public class IndexModel(IGetAllUsers getAllUsers, IGetSecurityDashboard getSecurityDashboard) : RtsPermissionPageModel
{
    protected override string RequiredPermission => "rts.dashboard.view";
    public Actor? Actor { get; private set; }
    public List<User> Users { get; private set; } = [];
    public SecurityDashboardData Security { get; private set; } = new();

    public void OnGet()
    {
        Actor = HttpContext.GetActor();

        if (Actor?.UserType == UserType.SysAdmin)
        {
            Users = getAllUsers.Respond();
            Security = getSecurityDashboard.Respond();
        }
    }
}
