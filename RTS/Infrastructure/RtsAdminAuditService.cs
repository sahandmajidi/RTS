using Entities.Administration;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Services.Common;
using Web.Common.Extensions;

namespace RTS.Infrastructure;

public sealed class RtsAdminAuditService(IDb db, ITimeService timeService) : IRtsAdminAuditService
{
    private static readonly HashSet<string> TargetIdNames = new(StringComparer.OrdinalIgnoreCase)
    {
        "id", "leadId", "activityId", "registrationId", "eventId", "roleId"
    };

    public void Record(PageHandlerExecutingContext executingContext, PageHandlerExecutedContext executedContext)
    {
        var httpContext = executingContext.HttpContext;
        var actor = httpContext.GetActor();
        var handlerName = executingContext.HandlerMethod?.Name ?? "unknown";
        var requestMethod = httpContext.Request.Method;

        if (!HttpMethods.IsPost(requestMethod) &&
            !(HttpMethods.IsGet(requestMethod) && handlerName.Equals("OnGetExport", StringComparison.Ordinal)))
            return;

        var entry = new AdminOperationAudit
        {
            ActorUserId = actor?.UserId,
            ActorName = Limit(actor?.FullName, 120, "کاربر ناشناس"),
            PagePath = Limit(httpContext.Request.Path.Value, 240, string.Empty),
            HandlerName = Limit(handlerName, 100, "unknown"),
            HttpMethod = Limit(requestMethod, 10, "unknown"),
            Outcome = GetOutcome(executedContext),
            TargetReference = GetTargetReference(executingContext),
            IpAddress = Limit(httpContext.Connection.RemoteIpAddress?.ToString(), 45, "unknown"),
            OccurredAtUtc = timeService.Now
        };

        db.Set<AdminOperationAudit>().Add(entry);
        db.Save();
    }

    public IReadOnlyList<AdminOperationAudit> GetRecent(int count = 100) => db.Query<AdminOperationAudit>()
        .OrderByDescending(item => item.OccurredAtUtc)
        .Take(Math.Clamp(count, 1, 500))
        .ToList();

    private static string GetOutcome(PageHandlerExecutedContext context)
    {
        if (context.Exception is not null && !context.ExceptionHandled)
            return "UnhandledException";

        return context.Result switch
        {
            StatusCodeResult status when status.StatusCode >= 400 => $"Http{status.StatusCode}",
            ObjectResult result when result.StatusCode >= 400 => $"Http{result.StatusCode}",
            RedirectResult or LocalRedirectResult or RedirectToPageResult or RedirectToActionResult => "Redirect",
            PageResult => "Page",
            _ => context.HttpContext.Response.StatusCode >= 400
                ? $"Http{context.HttpContext.Response.StatusCode}"
                : context.Result?.GetType().Name ?? "NoResult"
        };
    }

    private static string? GetTargetReference(PageHandlerExecutingContext context)
    {
        var ids = context.HandlerArguments
            .Where(argument => TargetIdNames.Contains(argument.Key) && argument.Value is int)
            .OrderBy(argument => argument.Key, StringComparer.Ordinal)
            .Select(argument => $"{argument.Key}={argument.Value}")
            .ToArray();

        var reference = string.Join(";", ids);
        return string.IsNullOrEmpty(reference) ? null : Limit(reference, 160, string.Empty);
    }

    private static string Limit(string? value, int maxLength, string fallback)
    {
        var normalized = string.IsNullOrWhiteSpace(value) ? fallback : value.Trim();
        return normalized.Length <= maxLength ? normalized : normalized[..maxLength];
    }
}
