using Entities.Content;
using Entities.Seminars;
using Microsoft.AspNetCore.Mvc;
using RTS.Infrastructure;
using Services.Content;
using Services.Seminars;

namespace RTS.Pages.App.Seminars;

public sealed class EditModel(IRtsSeminarService seminarService, IRtsCmsService cmsService) : RtsPermissionPageModel
{
    protected override string RequiredPermission => "rts.seminars.manage";

    [BindProperty]
    public SeminarEvent Seminar { get; set; } = new() { Capacity = 30, Status = SeminarEventStatus.Draft };

    [BindProperty]
    public int[] SpeakerIds { get; set; } = [];

    [BindProperty]
    public string StartsAtLocal { get; set; } = string.Empty;

    [BindProperty]
    public string EndsAtLocal { get; set; } = string.Empty;

    [BindProperty]
    public string RegistrationOpensAtLocal { get; set; } = string.Empty;

    [BindProperty]
    public string RegistrationClosesAtLocal { get; set; } = string.Empty;

    public IReadOnlyList<SeminarSpeaker> Speakers { get; private set; } = [];
    public IReadOnlyList<MediaAsset> MediaAssets { get; private set; } = [];

    public IActionResult OnGet(int? id)
    {
        if (id is not null)
        {
            var seminar = seminarService.GetSeminarForManagement(id.Value);
            if (seminar is null)
                return NotFound();
            Seminar = seminar;
            SpeakerIds = seminar.Speakers.Select(item => item.SeminarSpeakerId).ToArray();
            StartsAtLocal = RtsIranTime.ToInput(seminar.StartsAtUtc);
            EndsAtLocal = RtsIranTime.ToInput(seminar.EndsAtUtc);
            RegistrationOpensAtLocal = RtsIranTime.ToInput(seminar.RegistrationOpensAtUtc);
            RegistrationClosesAtLocal = RtsIranTime.ToInput(seminar.RegistrationClosesAtUtc);
        }
        LoadOptions();
        return Page();
    }

    public async Task<IActionResult> OnPostSaveAsync()
    {
        if (!RtsIranTime.TryParseInput(StartsAtLocal, out var startsAtUtc))
            ModelState.AddModelError(nameof(StartsAtLocal), "زمان شروع را وارد کنید.");
        if (!RtsIranTime.TryParseInput(EndsAtLocal, out var endsAtUtc))
            ModelState.AddModelError(nameof(EndsAtLocal), "زمان پایان را وارد کنید.");

        DateTime? registrationOpensAtUtc = null;
        DateTime? registrationClosesAtUtc = null;
        if (!string.IsNullOrWhiteSpace(RegistrationOpensAtLocal))
        {
            if (RtsIranTime.TryParseInput(RegistrationOpensAtLocal, out var parsedOpen))
                registrationOpensAtUtc = parsedOpen;
            else
                ModelState.AddModelError(nameof(RegistrationOpensAtLocal), "زمان شروع ثبت‌نام معتبر نیست.");
        }
        if (!string.IsNullOrWhiteSpace(RegistrationClosesAtLocal))
        {
            if (RtsIranTime.TryParseInput(RegistrationClosesAtLocal, out var parsedClose))
                registrationClosesAtUtc = parsedClose;
            else
                ModelState.AddModelError(nameof(RegistrationClosesAtLocal), "زمان پایان ثبت‌نام معتبر نیست.");
        }

        if (!ModelState.IsValid)
        {
            LoadOptions();
            return Page();
        }

        Seminar.StartsAtUtc = startsAtUtc;
        Seminar.EndsAtUtc = endsAtUtc;
        Seminar.RegistrationOpensAtUtc = registrationOpensAtUtc;
        Seminar.RegistrationClosesAtUtc = registrationClosesAtUtc;
        try
        {
            await seminarService.SaveSeminarAsync(Seminar, SpeakerIds);
            TempData["SuccessMessage"] = "رویداد ذخیره شد.";
            return RedirectToPage("/App/Seminars/Index");
        }
        catch (InvalidOperationException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            LoadOptions();
            return Page();
        }
    }

    private void LoadOptions()
    {
        var selectedIds = SpeakerIds.ToHashSet();
        Speakers = seminarService.GetSpeakers()
            .Where(item => item.IsActive || selectedIds.Contains(item.Id))
            .ToList();
        MediaAssets = cmsService.GetMediaAssets();
    }
}
