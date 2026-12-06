using System.ComponentModel.DataAnnotations;
using System.Reflection;
using System.Text;
using Entities.Seminars;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using RTS.Infrastructure;
using Services.Seminars;

namespace RTS.Pages.App.Seminars;

public sealed class RegistrationsModel(IRtsSeminarService seminarService) : RtsPermissionPageModel
{
    private const int PageSize = 50;

    protected override string RequiredPermission => "rts.seminars.manage";

    public IReadOnlyList<SeminarEvent> Seminars { get; private set; } = [];
    public IReadOnlyList<SeminarRegistration> Registrations { get; private set; } = [];
    public IReadOnlyList<SelectListItem> StatusOptions { get; private set; } = [];
    public int? SelectedEventId { get; private set; }
    public SeminarRegistrationStatus? SelectedStatus { get; private set; }
    public int CurrentPage { get; private set; } = 1;
    public int TotalCount { get; private set; }
    public int PageCount => Math.Max(1, (int)Math.Ceiling(TotalCount / (double)PageSize));
    public int PendingCount => Registrations.Count(item => item.Status == SeminarRegistrationStatus.Pending);
    public int ConfirmedCount => Registrations.Count(item => item.Status == SeminarRegistrationStatus.Confirmed);
    public int CancelledCount => Registrations.Count(item => item.Status == SeminarRegistrationStatus.Cancelled);
    public int AttendedCount => Registrations.Count(item => item.Status == SeminarRegistrationStatus.Attended);

    public void OnGet(int? eventId, SeminarRegistrationStatus? status, int page = 1)
    {
        SelectedEventId = eventId is > 0 ? eventId : null;
        SelectedStatus = status is not null && Enum.IsDefined(status.Value) ? status : null;
        TotalCount = seminarService.CountRegistrations(SelectedEventId, SelectedStatus);
        CurrentPage = Math.Clamp(page, 1, PageCount);
        LoadData();
    }

    public async Task<IActionResult> OnPostChangeStatusAsync(
        int registrationId,
        SeminarRegistrationStatus status,
        int? eventId,
        SeminarRegistrationStatus? filterStatus,
        int page = 1)
    {
        try
        {
            await seminarService.ChangeRegistrationStatusAsync(registrationId, status);
            TempData["SuccessMessage"] = "وضعیت ثبت‌نام به‌روزرسانی شد.";
        }
        catch (InvalidOperationException exception)
        {
            TempData["ErrorMessage"] = exception.Message;
        }
        return RedirectToPage(new { eventId, status = filterStatus, page = Math.Max(1, page) });
    }

    public IActionResult OnGetExport(int? eventId, SeminarRegistrationStatus? status)
    {
        var rows = seminarService.GetRegistrations(eventId, status);
        var csv = new StringBuilder();
        csv.AppendLine("کد پیگیری,رویداد,نام,موبایل,شهر,کارخانه,سمت,وضعیت,زمان ثبت,توضیحات");
        foreach (var item in rows)
        {
            csv.Append(Csv(item.TrackingCode)).Append(',')
                .Append(Csv(item.SeminarEvent?.Title ?? string.Empty)).Append(',')
                .Append(Csv(item.ContactName)).Append(',')
                .Append(Csv(item.Phone)).Append(',')
                .Append(Csv(item.City)).Append(',')
                .Append(Csv(item.Company)).Append(',')
                .Append(Csv(item.JobTitle)).Append(',')
                .Append(Csv(StatusLabel(item.Status))).Append(',')
                .Append(Csv(item.CreatedAtUtc.ToString("yyyy-MM-dd HH:mm:ss 'UTC'"))).Append(',')
                .Append(Csv(item.Notes)).AppendLine();
        }

        var bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(csv.ToString())).ToArray();
        return File(bytes, "text/csv; charset=utf-8", $"seminar-registrations-{DateTime.UtcNow:yyyyMMddHHmm}.csv");
    }

    public static string StatusLabel(SeminarRegistrationStatus status) => status.GetType()
        .GetMember(status.ToString()).FirstOrDefault()?.GetCustomAttribute<DisplayAttribute>()?.GetName() ?? status.ToString();

    public static string LocalDate(DateTime utc) => RtsIranTime.ToTehran(utc).ToString("yyyy/MM/dd HH:mm");

    private void LoadData()
    {
        Seminars = seminarService.GetSeminarsForManagement();
        Registrations = seminarService.GetRegistrationsPage(SelectedEventId, SelectedStatus, CurrentPage, PageSize);
        StatusOptions = Enum.GetValues<SeminarRegistrationStatus>()
            .Select(status => new SelectListItem(StatusLabel(status), ((int)status).ToString()))
            .ToList();
    }

    private static string Csv(string value)
    {
        var safe = value.TrimStart() is { Length: > 0 } trimmed && trimmed[0] is '=' or '+' or '-' or '@'
            ? "'" + value
            : value;
        return '"' + safe.Replace("\"", "\"\"") + '"';
    }
}
