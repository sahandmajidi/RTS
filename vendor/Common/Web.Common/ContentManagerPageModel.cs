using Entities.Common.Users;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Web.Common.Extensions;

namespace Web.Common;

public abstract class ContentManagerPageModel : AuthPageModel
{
    public override async Task OnPageHandlerExecutionAsync(
        PageHandlerExecutingContext context,
        PageHandlerExecutionDelegate next)
    {
        var actor = HttpContext.GetActor();

        if (actor == null || !actor.IsAuthenticated)
        {
            context.Result = new RedirectResult(LoginPath);
            return;
        }

        if (actor.UserType != UserType.SysAdmin &&
            actor.UserType != UserType.ContentManager)
        {
            context.Result = new RedirectResult(DashboardPath);
            return;
        }

        await next();
    }
}
