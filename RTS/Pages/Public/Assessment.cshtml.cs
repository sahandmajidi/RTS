using System.ComponentModel.DataAnnotations;
using Entities.Assessment;
using Microsoft.AspNetCore.Mvc;
using Services.Assessment;

namespace RTS.Pages.Public;

public sealed class AssessmentModel(IRtsAssessmentService assessmentService) : PublicPageModel
{
    [BindProperty]
    public AssessmentInput Input { get; set; } = new();

    public AssessmentQuestionnaire? Questionnaire { get; private set; }
    public AssessmentPublicResult? Result { get; private set; }
    public string? LookupMessage { get; private set; }
    public int QuestionCount => Questionnaire?.Sections.Sum(section => section.Questions.Count) ?? 0;
    public int StepCount => (Questionnaire?.Sections.Count ?? 0) + 2;

    public IActionResult OnGet(string? trackingCode)
    {
        LoadPageData();
        if (!string.IsNullOrWhiteSpace(trackingCode))
        {
            ViewData["Robots"] = "noindex,nofollow";
            Result = assessmentService.GetPublicResult(trackingCode.Trim().ToUpperInvariant());
            if (Result is null)
                LookupMessage = "نتیجه‌ای با این کد پیگیری پیدا نشد.";
        }

        return Page();
    }

    public async Task<IActionResult> OnPostSubmitAsync()
    {
        LoadPageData();
        if (Questionnaire is null)
        {
            ModelState.AddModelError(string.Empty, "در حال حاضر ارزیابی فعالی برای ثبت وجود ندارد.");
            return Page();
        }

        EnsureAnswersMatchQuestionnaire();
        if (!Input.Consent)
            ModelState.AddModelError("Input.Consent", "برای ثبت ارزیابی، با استفاده از اطلاعات برای پیگیری موافقت کنید.");
        if (!ModelState.IsValid)
            return Page();

        var outcome = await assessmentService.SubmitAsync(new AssessmentSubmitRequest
        {
            ContactName = Input.ContactName,
            Phone = Input.Phone,
            FactoryName = Input.FactoryName,
            City = Input.City,
            BusinessType = Input.BusinessType,
            MonthlyCapacity = Input.MonthlyCapacity,
            YearsOperating = Input.YearsOperating,
            Answers = Input.Answers.Select(item => new AssessmentAnswerInput
            {
                QuestionId = item.QuestionId,
                OptionId = item.OptionId
            }).ToArray()
        });

        if (!outcome.Succeeded)
        {
            ModelState.AddModelError(string.Empty, outcome.Error ?? "ثبت ارزیابی انجام نشد.");
            return Page();
        }

        return RedirectToPage(new { trackingCode = outcome.Result!.TrackingCode });
    }

    private void LoadPageData()
    {
        Questionnaire = assessmentService.GetPublishedQuestionnaire();
        ViewData["Title"] = "ارزیابی کارخانه یا کارگاه";
        ViewData["SeoTitle"] = "ارزیابی کارخانه تیرچه | جمال رحیمی‌پور و RTS";
        ViewData["MetaDescription"] = "وضعیت مدیریت، تولید، کنترل کیفیت، انبار، نیروی انسانی و سودآوری کارخانه‌ی تیرچه را در ارزیابی اولیه RTS بررسی کنید.";
        ViewData["CanonicalUrl"] = "https://jamalrahimi.com/assessment";
        EnsureAnswersMatchQuestionnaire();
    }

    private void EnsureAnswersMatchQuestionnaire()
    {
        if (Questionnaire is null)
            return;

        var existingAnswers = Input.Answers
            .GroupBy(item => item.QuestionId)
            .ToDictionary(group => group.Key, group => group.First());
        Input.Answers = Questionnaire.Sections
            .SelectMany(section => section.Questions)
            .Select(question => new AnswerInput
            {
                QuestionId = question.Question.Id,
                OptionId = existingAnswers.GetValueOrDefault(question.Question.Id)?.OptionId
            })
            .ToList();
    }

    public sealed class AssessmentInput
    {
        [Required(ErrorMessage = "نام کارخانه الزامی است."), StringLength(160)]
        public string FactoryName { get; set; } = string.Empty;

        [Required(ErrorMessage = "شهر الزامی است."), StringLength(100)]
        public string City { get; set; } = string.Empty;

        [StringLength(160)]
        public string BusinessType { get; set; } = string.Empty;

        [Range(typeof(decimal), "0", "1000000000", ErrorMessage = "ظرفیت ماهانه نمی‌تواند منفی باشد.")]
        public decimal? MonthlyCapacity { get; set; }

        [Range(0, 200, ErrorMessage = "سابقه فعالیت باید بین صفر تا ۲۰۰ سال باشد.")]
        public int? YearsOperating { get; set; }

        [Required(ErrorMessage = "نام و نام خانوادگی الزامی است."), StringLength(160)]
        public string ContactName { get; set; } = string.Empty;

        [Required(ErrorMessage = "شماره همراه الزامی است."), StringLength(30)]
        [RegularExpression("^[0-9۰-۹٠-٩+()\\-\\s]{10,18}$", ErrorMessage = "شماره همراه را بررسی کنید.")]
        public string Phone { get; set; } = string.Empty;

        public bool Consent { get; set; }
        public List<AnswerInput> Answers { get; set; } = [];
    }

    public sealed class AnswerInput
    {
        public int QuestionId { get; set; }
        public int? OptionId { get; set; }
    }
}
