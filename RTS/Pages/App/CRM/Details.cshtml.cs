using System.ComponentModel.DataAnnotations;
using Entities.Assessment;
using Microsoft.AspNetCore.Mvc;
using RTS.Infrastructure;
using RTS.Pages.App;
using Services.Assessment;
using Web.Common.Extensions;

namespace RTS.Pages.App.CRM;

public sealed class DetailsModel(IRtsCrmService crmService) : RtsPermissionPageModel
{
    protected override string RequiredPermission => "rts.leads.manage";

    [BindProperty]
    public StatusInput StatusUpdate { get; set; } = new();

    [BindProperty]
    public NoteInput Note { get; set; } = new();

    [BindProperty]
    public TaskInput FollowUp { get; set; } = new();

    public CrmLeadDetails? Details { get; private set; }
    public int LeadId { get; private set; }

    public IActionResult OnGet(int leadId)
    {
        Load(leadId);
        return Details is null ? NotFound() : Page();
    }

    public IActionResult OnPostUpdateStatus(int leadId)
    {
        try
        {
            crmService.UpdateStatus(leadId, StatusUpdate.Status, ActorName);
            TempData["SuccessMessage"] = "وضعیت سرنخ به‌روزرسانی شد.";
            return RedirectToPage(new { leadId });
        }
        catch (InvalidOperationException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            return LoadAndPage(leadId);
        }
    }

    public IActionResult OnPostAddNote(int leadId)
    {
        if (string.IsNullOrWhiteSpace(Note.Text))
            ModelState.AddModelError(nameof(Note.Text), "متن یادداشت را وارد کنید.");
        else if (Note.Text.Length > 1000)
            ModelState.AddModelError(nameof(Note.Text), "یادداشت حداکثر ۱۰۰۰ نویسه دارد.");
        if (!ModelState.IsValid)
            return LoadAndPage(leadId);
        try
        {
            crmService.AddInternalNote(leadId, Note.Text, ActorName);
            TempData["SuccessMessage"] = "یادداشت داخلی ثبت شد.";
            return RedirectToPage(new { leadId });
        }
        catch (InvalidOperationException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            return LoadAndPage(leadId);
        }
    }

    public IActionResult OnPostAddTask(int leadId)
    {
        if (string.IsNullOrWhiteSpace(FollowUp.Description))
            ModelState.AddModelError(nameof(FollowUp.Description), "شرح وظیفه را وارد کنید.");
        else if (FollowUp.Description.Length > 1000)
            ModelState.AddModelError(nameof(FollowUp.Description), "شرح وظیفه حداکثر ۱۰۰۰ نویسه دارد.");
        DateTime? dueAtUtc = null;
        if (!string.IsNullOrWhiteSpace(FollowUp.DueAtLocal))
        {
            if (RtsIranTime.TryParseInput(FollowUp.DueAtLocal, out var parsed))
                dueAtUtc = parsed;
            else
                ModelState.AddModelError(nameof(FollowUp.DueAtLocal), "زمان موعد را بررسی کنید.");
        }
        if (!ModelState.IsValid)
            return LoadAndPage(leadId);
        try
        {
            crmService.AddFollowUpTask(leadId, FollowUp.Description, dueAtUtc, ActorName);
            TempData["SuccessMessage"] = "وظیفه پیگیری ثبت شد.";
            return RedirectToPage(new { leadId });
        }
        catch (InvalidOperationException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            return LoadAndPage(leadId);
        }
    }

    public IActionResult OnPostCompleteTask(int leadId, int activityId)
    {
        try
        {
            crmService.CompleteFollowUpTask(activityId, ActorName);
            TempData["SuccessMessage"] = "وظیفه انجام‌شده ثبت شد.";
            return RedirectToPage(new { leadId });
        }
        catch (InvalidOperationException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            return LoadAndPage(leadId);
        }
    }

    public static string DisplayName<TEnum>(TEnum value) where TEnum : struct, Enum =>
        typeof(TEnum).GetMember(value.ToString()).FirstOrDefault()?
            .GetCustomAttributes(typeof(DisplayAttribute), false).OfType<DisplayAttribute>().FirstOrDefault()?.GetName()
        ?? value.ToString();

    public static string ActivityTitle(LeadActivityType type) => type switch
    {
        LeadActivityType.AssessmentReceived => "ارزیابی اولیه دریافت شد",
        LeadActivityType.FollowUpTask => "وظیفه پیگیری",
        LeadActivityType.StatusChanged => "تغییر وضعیت",
        LeadActivityType.PublicRequestReceived => "درخواست عمومی دریافت شد",
        LeadActivityType.InternalNote => "یادداشت داخلی",
        _ => type.ToString()
    };

    public static string LocalDate(DateTime? utc) => utc is null ? "بدون موعد" :
        RtsIranTime.ToTehran(utc.Value).ToString("yyyy/MM/dd HH:mm");

    private string ActorName => HttpContext.GetActor()?.FullName ?? User.Identity?.Name ?? "کاربر پنل";

    private void Load(int leadId)
    {
        LeadId = leadId;
        Details = crmService.GetLeadDetails(leadId);
        if (Details is not null)
            StatusUpdate.Status = Details.Lead.Status;
    }

    private IActionResult LoadAndPage(int leadId)
    {
        Load(leadId);
        return Details is null ? NotFound() : Page();
    }

    public sealed class StatusInput
    {
        public LeadStatus Status { get; set; }
    }

    public sealed class NoteInput
    {
        public string Text { get; set; } = string.Empty;
    }

    public sealed class TaskInput
    {
        public string Description { get; set; } = string.Empty;

        public string DueAtLocal { get; set; } = string.Empty;
    }
}
