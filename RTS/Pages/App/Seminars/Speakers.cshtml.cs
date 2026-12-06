using Entities.Content;
using Entities.Seminars;
using Microsoft.AspNetCore.Mvc;
using Services.Content;
using Services.Seminars;

namespace RTS.Pages.App.Seminars;

public sealed class SpeakersModel(IRtsSeminarService seminarService, IRtsCmsService cmsService) : RtsPermissionPageModel
{
    protected override string RequiredPermission => "rts.seminars.manage";

    [BindProperty]
    public SeminarSpeaker Speaker { get; set; } = new() { IsActive = true };

    public IReadOnlyList<SeminarSpeaker> Speakers { get; private set; } = [];
    public IReadOnlyList<MediaAsset> MediaAssets { get; private set; } = [];

    public IActionResult OnGet(int? id)
    {
        if (id is not null)
        {
            var speaker = seminarService.GetSpeaker(id.Value);
            if (speaker is null)
                return NotFound();
            Speaker = speaker;
        }
        LoadData();
        return Page();
    }

    public IActionResult OnPostSave()
    {
        if (!ModelState.IsValid)
        {
            LoadData();
            return Page();
        }
        try
        {
            seminarService.SaveSpeaker(Speaker);
            TempData["SuccessMessage"] = "اطلاعات سخنران ذخیره شد.";
            return RedirectToPage("/App/Seminars/Speakers");
        }
        catch (InvalidOperationException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            LoadData();
            return Page();
        }
    }

    public IActionResult OnPostDeactivate(int id)
    {
        try
        {
            seminarService.DeactivateSpeaker(id);
            TempData["SuccessMessage"] = "سخنران غیرفعال شد؛ سوابق رویدادها حفظ شده‌اند.";
        }
        catch (InvalidOperationException exception)
        {
            TempData["ErrorMessage"] = exception.Message;
        }
        return RedirectToPage();
    }

    private void LoadData()
    {
        Speakers = seminarService.GetSpeakers();
        MediaAssets = cmsService.GetMediaAssets();
    }
}
