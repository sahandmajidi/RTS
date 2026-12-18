using Entities.Common.Users;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Web.Common.Extensions;

namespace Web.Common;

public abstract class SysAdminPageModel : AuthPageModel
{
    public override async Task OnPageHandlerExecutionAsync(PageHandlerExecutingContext context, PageHandlerExecutionDelegate next)
    {
        var actor = HttpContext.GetActor();

        if (actor == null || actor.IsAuthenticated == false)
        {
            context.Result = new RedirectResult(LoginPath);
            return;
        }

        if (actor.UserType != UserType.SysAdmin)
        {
            context.Result = new RedirectResult(DashboardPath);
            return;
        }

        await next();
    }
}
