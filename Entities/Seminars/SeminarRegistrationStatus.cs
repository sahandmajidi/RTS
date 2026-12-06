using System.ComponentModel.DataAnnotations;

namespace Entities.Seminars;

public enum SeminarRegistrationStatus
{
    [Display(Name = "در انتظار بررسی")]
    Pending = 1,

    [Display(Name = "تأییدشده")]
    Confirmed = 2,

    [Display(Name = "لغوشده")]
    Cancelled = 3,

    [Display(Name = "حاضر")]
    Attended = 4
}
