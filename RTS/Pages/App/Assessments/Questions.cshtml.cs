using System.ComponentModel.DataAnnotations;
using Entities.Assessment;
using Microsoft.AspNetCore.Mvc;
using RTS.Pages.App;
using Services.Assessment;

namespace RTS.Pages.App.Assessments;

public sealed class QuestionsModel(IRtsAssessmentService assessmentService) : RtsPermissionPageModel
{
    protected override string RequiredPermission => "rts.assessments.manage";

    [BindProperty(SupportsGet = true)]
    public int? EditSectionId { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? EditQuestionId { get; set; }

    [BindProperty]
    public AssessmentTemplate Template { get; set; } = new();

    [BindProperty]
    public AssessmentSection Section { get; set; } = NewSection();

    [BindProperty]
    public AssessmentQuestion Question { get; set; } = new() { IsActive = true, IsRequired = true, Weight = 1 };

    [BindProperty]
    public List<OptionInput> Options { get; set; } = NewOptions();

    public IReadOnlyList<AssessmentSection> Sections { get; private set; } = [];
    public IReadOnlyList<AssessmentQuestionManagementRow> Questions { get; private set; } = [];

    public IActionResult OnGet()
    {
        LoadData();
        if (EditSectionId is int sectionId)
        {
            var section = assessmentService.GetSectionForManagement(sectionId);
            if (section is null)
                return NotFound();
            Section = section;
        }

        if (EditQuestionId is int questionId)
        {
            var question = assessmentService.GetQuestionForManagement(questionId);
            if (question is null)
                return NotFound();
            Question = question;
            Options = assessmentService.GetQuestionOptionsForManagement(questionId).Select(item => new OptionInput
            {
                Id = item.Id,
                Title = item.Title,
                Score = item.Score,
                IsActive = item.IsActive
            }).ToList();
            while (Options.Count < 5)
                Options.Add(NewOptions()[Options.Count]);
        }

        return Page();
    }

    public IActionResult OnPostSaveTemplate()
    {
        if (!ModelStateIsValidFor(nameof(Template)))
            return ReturnWithData();
        try
        {
            assessmentService.SaveTemplate(Template);
            TempData["SuccessMessage"] = "تنظیمات نتیجه ارزیابی ذخیره شد.";
            return RedirectToPage();
        }
        catch (InvalidOperationException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            return ReturnWithData();
        }
    }

    public IActionResult OnPostSaveSection()
    {
        if (!ModelStateIsValidFor(nameof(Section)))
            return ReturnWithData();
        try
        {
            assessmentService.SaveSection(Section);
            TempData["SuccessMessage"] = "محور ارزیابی ذخیره شد.";
            return RedirectToPage();
        }
        catch (InvalidOperationException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            return ReturnWithData();
        }
    }

    public IActionResult OnPostSaveQuestion()
    {
        if (!ModelStateIsValidFor(nameof(Question)) || !ModelStateIsValidFor(nameof(Options)))
            return ReturnWithData();
        try
        {
            assessmentService.SaveQuestion(Question, Options.Select(item => new AssessmentOption
            {
                Id = item.Id,
                Title = item.Title,
                Score = item.Score,
                IsActive = item.IsActive
            }).ToArray());
            TempData["SuccessMessage"] = "پرسش و گزینه‌های آن ذخیره شد.";
            return RedirectToPage();
        }
        catch (InvalidOperationException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            return ReturnWithData();
        }
    }

    private IActionResult ReturnWithData()
    {
        LoadData();
        return Page();
    }

    private bool ModelStateIsValidFor(string prefix) => ModelState
        .Where(item => item.Key.Equals(prefix, StringComparison.OrdinalIgnoreCase) ||
                       item.Key.StartsWith(prefix + ".", StringComparison.OrdinalIgnoreCase) ||
                       item.Key.StartsWith(prefix + "[", StringComparison.OrdinalIgnoreCase))
        .All(item => item.Value?.Errors.Count is 0 or null);

    private void LoadData()
    {
        if (Template.Id == 0)
            Template = assessmentService.GetTemplateForManagement();
        Sections = assessmentService.GetSectionsForManagement();
        Questions = assessmentService.GetQuestionsForManagement();
        if (Question.AssessmentSectionId == 0 && Sections.Count > 0)
            Question.AssessmentSectionId = Sections[0].Id;
    }

    private static AssessmentSection NewSection() => new() { IsActive = true, Weight = 1, SortOrder = 10 };

    private static List<OptionInput> NewOptions() =>
    [
        new() { Title = "تعریف نشده یا موردی", Score = 1, IsActive = true },
        new() { Title = "تا حدی انجام می‌شود", Score = 2, IsActive = true },
        new() { Title = "بخشی منظم است", Score = 3, IsActive = true },
        new() { Title = "معمولاً منظم است", Score = 4, IsActive = true },
        new() { Title = "مستند و سنجش‌پذیر است", Score = 5, IsActive = true }
    ];

    public sealed class OptionInput
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "متن گزینه الزامی است."), StringLength(160)]
        public string Title { get; set; } = string.Empty;

        [Range(1, 5, ErrorMessage = "امتیاز باید بین ۱ تا ۵ باشد.")]
        public int Score { get; set; }

        public bool IsActive { get; set; }
    }
}
