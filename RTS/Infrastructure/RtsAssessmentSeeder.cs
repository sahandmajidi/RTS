using Entities.Assessment;
using Services.Common;

namespace RTS.Infrastructure;

public static class RtsAssessmentSeeder
{
    private static readonly (string Code, string Title, string Description, string Question, string Prompt)[] InitialSections =
    [
        ("management", "مدیریت و ساختار سازمانی", "شفافیت مسئولیت‌ها، اختیارها و تصمیم‌گیری در مجموعه.", "ساختار و مسئولیت‌ها", "مسئولیت‌ها و اختیارهای کلیدی در کارخانه شما تا چه اندازه روشن است؟"),
        ("production", "برنامه‌ریزی و کنترل تولید", "برنامه‌ریزی ظرفیت، پایش تولید و رسیدگی به توقف‌ها.", "برنامه‌ریزی تولید", "برنامه تولید و میزان تحقق آن تا چه اندازه منظم ثبت و پیگیری می‌شود؟"),
        ("quality", "کنترل کیفیت", "استاندارد محصول، کنترل حین تولید و رسیدگی به عدم انطباق.", "کنترل کیفیت محصول", "کنترل کیفیت مواد اولیه و محصول نهایی تا چه اندازه تعریف و مستند شده است؟"),
        ("inventory", "انبار و مواد اولیه", "ثبت موجودی، گردش مواد و مدیریت تأمین.", "مدیریت مواد اولیه", "موجودی مواد اولیه و مصرف آن در تولید تا چه اندازه دقیق ثبت می‌شود؟"),
        ("people", "نیروی انسانی", "آموزش، ارزیابی و پایداری عملکرد تیم.", "توسعه و مدیریت تیم", "وظایف، آموزش و ارزیابی عملکرد کارکنان تا چه اندازه منظم انجام می‌شود؟"),
        ("finance", "مالی، فروش و سودآوری", "شناخت بهای تمام‌شده، قیمت‌گذاری و پیگیری فروش.", "شناخت سودآوری", "بهای تمام‌شده و سود هر محصول تا چه اندازه با اطلاعات قابل اتکا محاسبه می‌شود?")
    ];

    private static readonly string[] InitialOptions =
    [
        "تعریف نشده یا به‌صورت موردی انجام می‌شود",
        "تا حدی انجام می‌شود اما پایدار نیست",
        "بخشی از کار منظم است و بخشی وابسته به افراد",
        "معمولاً منظم و قابل پیگیری انجام می‌شود",
        "مستند است و با شاخص‌های روشن پایش می‌شود"
    ];

    public static void Seed(IDb db)
    {
        var template = db.Set<AssessmentTemplate>().SingleOrDefault(item => item.Code == "factory-baseline");
        if (template is null)
        {
            template = db.Set<AssessmentTemplate>().Add(new AssessmentTemplate
            {
                Code = "factory-baseline",
                Title = "ارزیابی اولیه کارخانه",
                Introduction = "به چند پرسش کوتاه درباره وضعیت کارخانه پاسخ دهید. نتیجه برای گفت‌وگوی اولیه و تعیین اولویت‌های بهبود است و جایگزین ارزیابی حضوری فنی نیست.",
                IsPublished = true,
                NeedsAttentionBelowPercent = 40,
                ReadyToGrowAtPercent = 70
            }).Entity;
            db.Save();
        }

        for (var index = 0; index < InitialSections.Length; index++)
        {
            var definition = InitialSections[index];
            var section = db.Set<AssessmentSection>().SingleOrDefault(item =>
                item.AssessmentTemplateId == template.Id && item.Code == definition.Code);
            if (section is null)
            {
                section = db.Set<AssessmentSection>().Add(new AssessmentSection
                {
                    AssessmentTemplateId = template.Id,
                    Code = definition.Code,
                    Title = definition.Title,
                    Description = definition.Description,
                    SortOrder = (index + 1) * 10,
                    Weight = 1,
                    IsActive = true
                }).Entity;
                db.Save();
            }

            if (db.Set<AssessmentQuestion>().Any(item => item.AssessmentSectionId == section.Id))
                continue;

            var question = db.Set<AssessmentQuestion>().Add(new AssessmentQuestion
            {
                AssessmentSectionId = section.Id,
                Title = definition.Question,
                Prompt = definition.Prompt,
                SortOrder = 10,
                Weight = 1,
                IsRequired = true,
                IsActive = true
            }).Entity;
            db.Save();

            for (var score = 1; score <= InitialOptions.Length; score++)
            {
                db.Set<AssessmentOption>().Add(new AssessmentOption
                {
                    AssessmentQuestionId = question.Id,
                    Title = InitialOptions[score - 1],
                    Score = score,
                    SortOrder = score * 10,
                    IsActive = true
                });
            }

            db.Save();
        }
    }
}
