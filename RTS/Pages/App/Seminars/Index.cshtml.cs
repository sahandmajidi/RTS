using Entities.Seminars;
using Microsoft.AspNetCore.Mvc;
using RTS.Infrastructure;
using Services.Seminars;

namespace RTS.Pages.App.Seminars;

public sealed class IndexModel(IRtsSeminarService seminarService) : RtsPermissionPageModel
{
    protected override string RequiredPermission => "rts.seminars.manage";
    public IReadOnlyList<SeminarEvent> Seminars { get; private set; } = [];

    public void OnGet() => Seminars = seminarService.GetSeminarsForManagement();

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        try
        {
            await seminarService.DeleteSeminarAsync(id);
            TempData["SuccessMessage"] = "رویداد حذف شد.";
        }
        catch (InvalidOperationException exception)
        {
            TempData["ErrorMessage"] = exception.Message;
        }
        return RedirectToPage();
    }

    public static string StatusLabel(SeminarEventStatus status) => status switch
    {
        SeminarEventStatus.Draft => "پیش‌نویس",
        SeminarEventStatus.Published => "منتشرشده",
        SeminarEventStatus.Cancelled => "لغوشده",
        SeminarEventStatus.Completed => "برگزارشده",
        _ => "نامشخص"
    };

    public static string FormatDate(DateTime utc) => RtsIranTime.ToTehran(utc).ToString("yyyy/MM/dd HH:mm");
}
