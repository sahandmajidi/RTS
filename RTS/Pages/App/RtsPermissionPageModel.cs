using Web.Common;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using RTS.Infrastructure;

namespace RTS.Pages.App;

public abstract class RtsPermissionPageModel : PermissionPageModel
{
    protected override string PermissionApplicationKey => "rts";

    public override Task OnPageHandlerExecutionAsync(
        PageHandlerExecutingContext context,
        PageHandlerExecutionDelegate next)
    {
        return base.OnPageHandlerExecutionAsync(context, async () =>
        {
            var executedContext = await next();
            try
            {
                var auditService = context.HttpContext.RequestServices.GetRequiredService<IRtsAdminAuditService>();
                auditService.Record(context, executedContext);
            }
            catch (Exception exception)
            {
                var logger = context.HttpContext.RequestServices
                    .GetRequiredService<ILogger<RtsPermissionPageModel>>();
                logger.LogError(exception, "Could not persist admin operation audit for {Path} handler {Handler}.",
                    context.HttpContext.Request.Path, context.HandlerMethod?.Name);
            }

            return executedContext;
        });
    }
}
