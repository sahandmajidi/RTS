using Entities.Assessment;
using Services.Common;

namespace RTS.Infrastructure;

public static class RtsDiagnosticSeeder
{
    private static readonly (string Code, string Title, string[] Questions)[] Sections =
    [
        ("management", "مدیریت و ساختار سازمانی", [
            "آیا مسئولیت هر واحد و جایگاه افراد در کارگاه به‌روشنی تعریف شده است؟",
            "در نبود مدیر، تصمیم‌های روزمره تا چه اندازه بدون توقف انجام می‌شوند؟",
            "آیا کارکنان شرح وظایف مکتوب و قابل مراجعه دارند؟",
            "تداخل مسئولیت‌ها میان کارکنان چقدر در روند کار اختلال ایجاد می‌کند؟",
            "آیا برای ارزیابی عملکرد کارگاه شاخص‌های مشخص و دوره‌ای دارید؟"]),
        ("production", "برنامه‌ریزی تولید", [
            "آیا مقدار و زمان تولید روزانه پیش از شروع کار مشخص می‌شود؟",
            "برنامه تولید تا چه اندازه با سفارش‌ها و موعد تحویل مشتری هماهنگ است؟",
            "آیا ظرفیت عملی تولید با توجه به تجهیزات و نیروی کار محاسبه شده است؟",
            "در مواجهه با سفارش‌های فوری، تولید طبق برنامه پیش می‌رود یا واکنشی است؟",
            "آیا اولویت اجرای سفارش‌ها بر اساس قواعد مشخص تعیین می‌شود؟"]),
        ("quality", "کنترل کیفیت", [
            "آیا کنترل کیفیت در مراحل تولید طبق روش مشخص انجام و ثبت می‌شود؟",
            "آیا جوش و اتصالات خرپا با معیارهای معین بررسی و نتیجه ثبت می‌شود؟",
            "آیا برای کنترل کیفیت بتن، روش آزمون و پیگیری نتایج وجود دارد؟",
            "پیش از ارسال محصول، آیا چک‌لیست نهایی کنترل و تأیید می‌شود؟",
            "آیا ایرادهای محصول ثبت، علت‌یابی و برای جلوگیری از تکرار اصلاح می‌شوند؟"]),
        ("inventory", "انبار و مدیریت مواد اولیه", [
            "آیا انبار کارگاه دارای روش منظم ثبت، دسته‌بندی و تحویل اقلام است؟",
            "آیا مقدار موجودی مواد اولیه را در هر زمان می‌توان با اطمینان گزارش کرد؟",
            "آیا میزان مصرف میلگرد برای هر سفارش به‌صورت واقعی ثبت می‌شود؟",
            "آیا ورود و خروج تمام اقلام انبار با سند قابل پیگیری ثبت می‌شود؟",
            "آیا خرید مواد اولیه بر اساس پیش‌بینی مصرف و برنامه تولید انجام می‌شود؟"]),
        ("people", "مدیریت نیروی انسانی", [
            "آیا برای آموزش و ارتقای مهارت کارکنان برنامه‌ای منظم وجود دارد؟",
            "اگر یک نیروی کلیدی حاضر نباشد، تولید تا چه اندازه بدون وقفه ادامه می‌یابد؟",
            "آیا کارکنان از معیارهای تشویق و انگیزه‌بخشی آگاهی روشنی دارند؟",
            "آیا شیوه پرداخت پاداش و اعمال تذکر یا جریمه شفاف و منصفانه است؟",
            "آیا اختلاف‌های کاری به‌موقع شناسایی و با روشی مشخص حل‌وفصل می‌شوند؟"]),
        ("finance", "مالی و سودآوری", [
            "آیا بهای تمام‌شده واقعی تولید یک متر تیرچه را دقیق محاسبه می‌کنید؟",
            "آیا گزارش منظم و به‌روز درآمد، هزینه و سود و زیان در دسترس است؟",
            "آیا هزینه‌های پنهان مانند ضایعات، دوباره‌کاری و توقف تولید ثبت می‌شوند؟",
            "آیا قیمت فروش بر پایه هزینه واقعی و حاشیه سود هدف تعیین می‌شود؟",
            "آیا سود هر متر تیرچه به‌طور مستمر محاسبه و تغییرات آن بررسی می‌شود؟"])
    ];

    public static void Seed(IDb db)
    {
        if (db.Set<AssessmentTemplate>().Any(item => item.Code == "factory-diagnostic-30")) return;

        using var transaction = db.BeginTransactionAsync().GetAwaiter().GetResult();
        var template = db.Set<AssessmentTemplate>().Add(new AssessmentTemplate
        {
            Code = "factory-diagnostic-30",
            Title = "ارزیابی کارخانه تیرچه",
            Introduction = "با پاسخ به ۳۰ پرسش در شش حوزه، وضعیت کارگاه را بررسی کنید و نتیجه ارزیابی را ببینید.",
            IsPublished = false
        }).Entity;
        db.Save();
        for (var sectionIndex = 0; sectionIndex < Sections.Length; sectionIndex++)
        {
            var definition = Sections[sectionIndex];
            var section = db.Set<AssessmentSection>().Add(new AssessmentSection
            {
                AssessmentTemplateId = template.Id, Code = definition.Code, Title = definition.Title,
                Description = "", SortOrder = (sectionIndex + 1) * 10, Weight = 1, IsActive = true
            }).Entity;
            db.Save();
            for (var index = 0; index < definition.Questions.Length; index++)
            {
                var question = db.Set<AssessmentQuestion>().Add(new AssessmentQuestion
                {
                    AssessmentSectionId = section.Id, Title = definition.Questions[index], Prompt = "",
                    SortOrder = (index + 1) * 10, Weight = 1, IsRequired = true, IsActive = true
                }).Entity;
                db.Save();
                var labels = new[] { "ضعیف / فاقد ساختار", "نیمه‌ساختاریافته", "منظم و قابل اتکا" };
                var scores = new[] { 1, 3, 5 };
                for (var option = 0; option < scores.Length; option++)
                    db.Set<AssessmentOption>().Add(new AssessmentOption
                    {
                        AssessmentQuestionId = question.Id, Title = labels[option], Score = scores[option],
                        SortOrder = (option + 1) * 10, IsActive = true
                    });
                db.Save();
            }
        }
        foreach (var old in db.Set<AssessmentTemplate>().Where(item => item.IsPublished).ToList())
            old.IsPublished = false;
        template.IsPublished = true;
        db.Save();
        transaction.Commit();
    }
}
