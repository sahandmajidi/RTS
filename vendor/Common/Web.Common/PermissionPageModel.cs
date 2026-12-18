using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using Services.Common.Authorization;
using Web.Common.Extensions;

namespace Web.Common;

public abstract class PermissionPageModel : AuthPageModel
{
    protected virtual string PermissionApplicationKey => "common";
    protected abstract string RequiredPermission { get; }

    public override async Task OnPageHandlerExecutionAsync(
        PageHandlerExecutingContext context,
        PageHandlerExecutionDelegate next)
    {
        var actor = HttpContext.GetActor();

        if (actor is null || !actor.IsAuthenticated)
        {
            context.Result = new RedirectResult(LoginPath);
            return;
        }

        var permissionService = context.HttpContext.RequestServices.GetRequiredService<IPermissionService>();
        if (!permissionService.HasPermission(actor, PermissionApplicationKey, RequiredPermission))
        {
            context.Result = new RedirectResult(DashboardPath);
            return;
        }

        await next();
    }
}
