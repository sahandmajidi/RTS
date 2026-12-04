using System.ComponentModel.DataAnnotations;
using Entities.Assessment;
using Microsoft.AspNetCore.Mvc;
using RTS.Pages.App;
using Services.Assessment;
using Web.Common.Extensions;

namespace RTS.Pages.App.Assessments;

public sealed class IndexModel(IRtsAssessmentService assessmentService) : RtsPermissionPageModel
{
    protected override string RequiredPermission => "rts.assessments.manage";

    [BindProperty]
    public LeadStatusInput StatusUpdate { get; set; } = new();

    public IReadOnlyList<AssessmentSubmissionSummary> Submissions { get; private set; } = [];

    public void OnGet() => LoadData();

    public IActionResult OnPostUpdateStatus()
    {
        if (StatusUpdate.LeadId <= 0 || !Enum.IsDefined(StatusUpdate.Status))
        {
            ModelState.AddModelError(string.Empty, "وضعیت انتخاب‌شده معتبر نیست.");
            LoadData();
            return Page();
        }

        try
        {
            var actor = HttpContext.GetActor();
            assessmentService.UpdateLeadStatus(StatusUpdate.LeadId, StatusUpdate.Status, actor?.FullName ?? "پنل مدیریت");
            TempData["SuccessMessage"] = "وضعیت پیگیری درخواست به‌روزرسانی شد.";
            return RedirectToPage();
        }
        catch (InvalidOperationException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            LoadData();
            return Page();
        }
    }

    public static string StatusTitle(LeadStatus status) => typeof(LeadStatus).GetMember(status.ToString()).FirstOrDefault()?
        .GetCustomAttributes(typeof(DisplayAttribute), false).OfType<DisplayAttribute>().FirstOrDefault()?.GetName() ?? status.ToString();

    private void LoadData() => Submissions = assessmentService.GetRecentSubmissions();

    public sealed class LeadStatusInput
    {
        public int LeadId { get; set; }
        public LeadStatus Status { get; set; }
    }
}
