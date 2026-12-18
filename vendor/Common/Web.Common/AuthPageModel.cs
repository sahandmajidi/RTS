using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Web.Common.Extensions;

namespace Web.Common;

public abstract class AuthPageModel : BasePageModel
{
    protected virtual string LoginPath => "/login";
    protected virtual string DashboardPath => "/App/Index";

    public override async Task OnPageHandlerExecutionAsync(PageHandlerExecutingContext context, PageHandlerExecutionDelegate next)
    {
        var actor = HttpContext.GetActor();

        if (actor == null || actor.IsAuthenticated == false)
        {
            context.Result = new RedirectResult(LoginPath);
            return;
        }

        await next();
    }
}
