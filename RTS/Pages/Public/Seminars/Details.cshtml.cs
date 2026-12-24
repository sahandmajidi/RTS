using System.ComponentModel.DataAnnotations;
using Entities.Seminars;
using Microsoft.AspNetCore.Mvc;
using RTS.Infrastructure;
using Services.Seminars;

namespace RTS.Pages.Public.Seminars;

public sealed class DetailsModel(IRtsSeminarService seminarService) : PublicPageModel
{
    public SeminarEvent Seminar { get; private set; } = new();
    public bool RegistrationOpen { get; private set; }
    public int AvailableSeats => Math.Max(0, Seminar.Capacity - Seminar.ReservedSeats);
    public IReadOnlyList<string> DescriptionParagraphs => (Seminar.Description ?? string.Empty)
        .Replace("\r", string.Empty)
        .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    public string? RegistrationCode => TempData["SeminarRegistrationCode"] as string;

    [BindProperty]
    public RegistrationInput Registration { get; set; } = new();

    public IActionResult OnGet(string slug) => LoadSeminar(slug) ? Page() : NotFound();

    public async Task<IActionResult> OnPostRegisterAsync(string slug, CancellationToken cancellationToken)
    {
        if (!LoadSeminar(slug))
            return NotFound();

        if (!ModelState.IsValid)
            return Page();

        try
        {
            var code = await seminarService.RegisterAsync(Seminar.Id, new SeminarRegistration
            {
                ContactName = Registration.ContactName,
                Phone = Registration.Phone,
                City = Registration.City ?? string.Empty,
                Company = Registration.Company ?? string.Empty,
                JobTitle = Registration.JobTitle ?? string.Empty,
                Notes = Registration.Notes ?? string.Empty
            }, cancellationToken);
            TempData["SeminarRegistrationCode"] = code;
            return RedirectToPage(new { slug });
        }
        catch (InvalidOperationException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            LoadSeminar(slug);
            return Page();
        }
    }

    public static string LocalDate(DateTime utc) => RtsIranTime.ToTehran(utc).ToString("yyyy/MM/dd HH:mm");

    private bool LoadSeminar(string slug)
    {
        var seminar = seminarService.GetPublicSeminar(slug);
        if (seminar is null)
            return false;

        Seminar = seminar;
        RegistrationOpen = seminarService.CanRegister(seminar);
        var title = string.IsNullOrWhiteSpace(seminar.SeoTitle) ? seminar.Title + " | سمینارهای RTS" : seminar.SeoTitle;
        var description = string.IsNullOrWhiteSpace(seminar.SeoDescription) ? seminar.Summary : seminar.SeoDescription;
        var canonical = $"https://jamalrahimi.com/seminars/{Uri.EscapeDataString(seminar.Slug)}";
        ViewData["Title"] = seminar.Title;
        ViewData["SeoTitle"] = title;
        ViewData["MetaDescription"] = description;
        ViewData["CanonicalUrl"] = canonical;
        ViewData["OgType"] = "event";
        if (seminar.PosterMedia is not null)
            ViewData["OgImage"] = "https://jamalrahimi.com" + seminar.PosterMedia.Url;

        var eventSchema = new Dictionary<string, object>
        {
            ["@type"] = "Event",
            ["name"] = seminar.Title,
            ["description"] = description,
            ["startDate"] = RtsIranTime.ToTehranOffset(seminar.StartsAtUtc).ToString("O"),
            ["endDate"] = RtsIranTime.ToTehranOffset(seminar.EndsAtUtc).ToString("O"),
            ["eventStatus"] = seminar.Status == SeminarEventStatus.Completed
                ? "https://schema.org/EventCompleted"
                : "https://schema.org/EventScheduled",
            ["eventAttendanceMode"] = "https://schema.org/OfflineEventAttendanceMode",
            ["location"] = new Dictionary<string, object>
            {
                ["@type"] = "Place",
                ["name"] = seminar.Venue,
                ["address"] = new Dictionary<string, string> { ["@type"] = "PostalAddress", ["addressLocality"] = seminar.City, ["addressCountry"] = "IR" }
            },
            ["url"] = canonical,
            ["inLanguage"] = "fa-IR"
        };
        if (seminar.PosterMedia is not null)
            eventSchema["image"] = "https://jamalrahimi.com" + seminar.PosterMedia.Url;
        ViewData["StructuredData"] = eventSchema;
        return true;
    }

    public sealed class RegistrationInput
    {
        [Required(ErrorMessage = "نام و نام خانوادگی را وارد کنید."), StringLength(160)]
        public string ContactName { get; set; } = string.Empty;

        [Required(ErrorMessage = "شماره موبایل را وارد کنید."), StringLength(30)]
        public string Phone { get; set; } = string.Empty;

        [StringLength(100)]
        public string? City { get; set; }

        [StringLength(160)]
        public string? Company { get; set; }

        [StringLength(120)]
        public string? JobTitle { get; set; }

        [StringLength(1000)]
        public string? Notes { get; set; }
    }
}
