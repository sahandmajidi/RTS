using System.ComponentModel.DataAnnotations;

namespace Entities.Assessment;

public enum LeadRequestType
{
    [Display(Name = "ارزیابی اولیه کارخانه")]
    Assessment = 1,

    [Display(Name = "مشاوره اولیه رایگان")]
    FreeConsultation = 2,

    [Display(Name = "جلسه منتورینگ")]
    MentoringSession = 3,

    [Display(Name = "ارزیابی حضوری کارخانه")]
    OnsiteFactoryAssessment = 4
}
