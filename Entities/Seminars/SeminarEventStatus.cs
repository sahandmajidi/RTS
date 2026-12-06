using System.ComponentModel.DataAnnotations;

namespace Entities.Seminars;

public enum SeminarEventStatus
{
    [Display(Name = "پیش‌نویس")]
    Draft = 1,

    [Display(Name = "منتشرشده")]
    Published = 2,

    [Display(Name = "لغوشده")]
    Cancelled = 3,

    [Display(Name = "برگزارشده")]
    Completed = 4
}
