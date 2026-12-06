using System.ComponentModel.DataAnnotations;
using Entities.Assessment;
using Microsoft.AspNetCore.Mvc;
using Services.Assessment;

namespace RTS.Pages.Public;

public sealed class ContactModel(IRtsCrmService crmService) : PublicPageModel
{
    [BindProperty]
    public ContactInput Input { get; set; } = new();

    [TempData]
    public bool Submitted { get; set; }

    public IActionResult OnGet(string? type)
    {
        if (Enum.TryParse<LeadRequestType>(type, ignoreCase: true, out var requestType) && IsContactType(requestType))
            Input.RequestType = requestType;
        SetMetadata();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        SetMetadata();
        if (!IsContactType(Input.RequestType))
            ModelState.AddModelError("Input.RequestType", "نوع درخواست را انتخاب کنید.");
        if (!Input.Consent)
            ModelState.AddModelError("Input.Consent", "برای پیگیری درخواست، موافقت با استفاده از اطلاعات تماس لازم است.");
        if (!string.IsNullOrWhiteSpace(Input.Website))
        {
            Submitted = true;
            return RedirectToPage();
        }
        if (!ModelState.IsValid)
            return Page();

        try
        {
            await crmService.CreatePublicRequestAsync(new PublicLeadRequest
            {
                RequestType = Input.RequestType,
                ContactName = Input.ContactName,
                Phone = NormalizePhone(Input.Phone),
                Company = Input.Company,
                City = Input.City,
                JobTitle = Input.JobTitle,
                Message = Input.Message
            });
            Submitted = true;
            return RedirectToPage();
        }
        catch (InvalidOperationException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            return Page();
        }
    }

    private void SetMetadata()
    {
        ViewData["Title"] = "درخواست مشاوره و منتورینگ کارخانه";
        ViewData["SeoTitle"] = "درخواست مشاوره رایگان، جلسه منتورینگ و ارزیابی کارخانه | جمال رحیمی‌پور";
        ViewData["MetaDescription"] = "برای مشاوره اولیه رایگان، جلسه منتورینگ یا ارزیابی حضوری کارخانه تیرچه با جمال رحیمی‌پور درخواست ثبت کنید تا برای هماهنگی با شما تماس بگیریم.";
        ViewData["CanonicalUrl"] = "https://jamalrahimi.com/contact";
    }

    private static bool IsContactType(LeadRequestType type) => type is LeadRequestType.FreeConsultation or
        LeadRequestType.MentoringSession or LeadRequestType.OnsiteFactoryAssessment;

    private static string NormalizePhone(string phone) => phone.Trim()
        .Replace('۰', '0').Replace('۱', '1').Replace('۲', '2').Replace('۳', '3').Replace('۴', '4')
        .Replace('۵', '5').Replace('۶', '6').Replace('۷', '7').Replace('۸', '8').Replace('۹', '9')
        .Replace('٠', '0').Replace('١', '1').Replace('٢', '2').Replace('٣', '3').Replace('٤', '4')
        .Replace('٥', '5').Replace('٦', '6').Replace('٧', '7').Replace('٨', '8').Replace('٩', '9');

    public sealed class ContactInput
    {
        [Required(ErrorMessage = "نام و نام خانوادگی را وارد کنید."), StringLength(160)]
        public string ContactName { get; set; } = string.Empty;

        [Required(ErrorMessage = "شماره همراه را وارد کنید."), StringLength(30)]
        [RegularExpression("^[0-9۰-۹٠-٩+()\\-\\s]{10,18}$", ErrorMessage = "شماره همراه را بررسی کنید.")]
        public string Phone { get; set; } = string.Empty;

        public LeadRequestType RequestType { get; set; } = LeadRequestType.FreeConsultation;

        [StringLength(160)]
        public string Company { get; set; } = string.Empty;

        [StringLength(100)]
        public string City { get; set; } = string.Empty;

        [StringLength(120)]
        public string JobTitle { get; set; } = string.Empty;

        [StringLength(2000)]
        public string Message { get; set; } = string.Empty;

        public bool Consent { get; set; }

        public string Website { get; set; } = string.Empty;
    }
}
