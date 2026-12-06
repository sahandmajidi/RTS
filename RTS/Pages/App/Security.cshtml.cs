using Microsoft.AspNetCore.Mvc.RazorPages;
using Entities.Administration;
using RTS.Infrastructure;
using Services.Common.Security;

namespace RTS.Pages.App;

public class SecurityModel(
    IGetSecurityDashboard getSecurityDashboard,
    IRtsAdminAuditService adminAuditService) : RtsPermissionPageModel
{
    protected override string RequiredPermission => "rts.security.view";
    public SecurityDashboardData Security { get; private set; } = new();
    public IReadOnlyList<AdminOperationAudit> RecentAdminOperations { get; private set; } = [];

    public void OnGet()
    {
        Security = getSecurityDashboard.Respond();
        RecentAdminOperations = adminAuditService.GetRecent();
    }

    public static string OutcomeTitle(string outcome) => outcome switch
    {
        "Redirect" => "انتقال",
        "Page" => "بازگشت به صفحه",
        "UnhandledException" => "خطای مدیریت‌نشده",
        "NoResult" => "بدون نتیجه",
        _ when outcome.StartsWith("Http", StringComparison.Ordinal) => $"پاسخ {outcome[4..]}",
        _ => outcome
    };
}
