using System.ComponentModel.DataAnnotations;

namespace Entities.Assessment;

public enum LeadStatus
{
    [Display(Name = "جدید")]
    New = 1,

    [Display(Name = "در حال پیگیری")]
    InProgress = 2,

    [Display(Name = "تماس انجام شد")]
    Contacted = 3,

    [Display(Name = "بسته‌شده")]
    Closed = 4,

    [Display(Name = "تبدیل‌شده به همکاری")]
    Converted = 5
}
