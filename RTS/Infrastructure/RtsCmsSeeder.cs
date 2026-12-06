using Entities.Content;
using Services.Common;

namespace RTS.Infrastructure;

public static class RtsCmsSeeder
{
    public static void Seed(IDb db)
    {
        var categories = new[]
        {
            new CategorySeed(ContentCategoryKind.Article, "تولید و کیفیت", "production-quality", "کنترل کیفیت، فرایند تولید و بهبود محصول", 10),
            new CategorySeed(ContentCategoryKind.Article, "مدیریت و سیستم‌سازی", "management-systems", "مدیریت عملیات، نقش‌ها و سیستم‌سازی کارخانه", 20),
            new CategorySeed(ContentCategoryKind.Article, "هزینه و رشد کسب‌وکار", "cost-and-growth", "بهای تمام‌شده، فروش و برنامه‌ریزی رشد", 30),
            new CategorySeed(ContentCategoryKind.Gallery, "تولید و کارخانه", "production-factory", "تصویرها و تجربه‌های میدانی کارخانه", 10),
            new CategorySeed(ContentCategoryKind.Gallery, "آموزش و رویداد", "learning-events", "رویدادها، آموزش و گفت‌وگوهای تخصصی", 20),
            new CategorySeed(ContentCategoryKind.Gallery, "منتورینگ و بهبود", "mentoring-improvement", "همراهی مدیران و مسیرهای بهبود", 30)
        };

        foreach (var categorySeed in categories)
        {
            if (db.Query<ContentCategory>().Any(item => item.Kind == categorySeed.Kind && item.Slug == categorySeed.Slug))
                continue;

            db.Set<ContentCategory>().Add(new ContentCategory
            {
                Kind = categorySeed.Kind,
                Name = categorySeed.Name,
                Slug = categorySeed.Slug,
                Description = categorySeed.Description,
                SortOrder = categorySeed.SortOrder,
                IsActive = true
            });
        }

        db.Save();

        var productionCategory = db.Query<ContentCategory>().Single(item => item.Kind == ContentCategoryKind.Article && item.Slug == "production-quality");
        var managementCategory = db.Query<ContentCategory>().Single(item => item.Kind == ContentCategoryKind.Article && item.Slug == "management-systems");
        var costCategory = db.Query<ContentCategory>().Single(item => item.Kind == ContentCategoryKind.Article && item.Slug == "cost-and-growth");

        var articles = new[]
        {
            new ArticleSeed(productionCategory.Id, "کنترل کیفیت تیرچه صنعتی از کجا شروع می‌شود؟", "industrial-tircheh-quality-control", "کنترل کیفیت فقط بررسی محصول در پایان خط نیست؛ از شناخت مواد اولیه و نقاط حساس فرایند شروع می‌شود.", """
                برای اینکه ایرادها زودتر دیده شوند، کارخانه باید بداند چه موادی وارد تولید شده‌اند، در هر مرحله چه چیزی باید کنترل شود و نتیجه‌ی بررسی کجا ثبت می‌شود. ثبت منظم این اطلاعات، مسئله را از تجربه‌ای شفاهی به داده‌ای قابل پیگیری تبدیل می‌کند.

                یک نقطه‌ی شروع عملی، ترسیم مسیر تولید و مشخص‌کردن نقاط حساس آن است: دریافت مواد اولیه، آماده‌سازی، اتصال اجزا، تولید و کنترل محصول نهایی. در هر مرحله باید مسئول بررسی، روش ثبت نتیجه و نحوه‌ی برخورد با مورد نامنطبق روشن باشد. معیارهای پذیرش را با استاندارد ملی معتبر، مشخصات فنی مصوب و نظر مهندس مسئول تطبیق دهید.

                وقتی سوابق کنترل کیفیت منظم باشند، مدیر می‌تواند تغییرات را در گذر زمان مقایسه کند، تکرار ایرادها را ببیند و آموزش یا اصلاح فرایند را بر اساس شواهد انجام دهد. در نتیجه گفت‌وگو درباره‌ی کیفیت از «به نظر می‌رسد بهتر شده» به «این شاخص در این بازه تغییر کرده» نزدیک‌تر می‌شود.
                """),
            new ArticleSeed(costCategory.Id, "بهای تمام‌شده‌ی تیرچه را چطور شفاف‌تر ببینیم؟", "tircheh-cost-calculation-guide", "برای قیمت‌گذاری قابل اتکا باید مقدار مصرف، نرخ مواد و هزینه‌های تولید با تاریخ و منبع روشن ثبت شوند.", """
                قیمت‌گذاری زمانی قابل اتکاتر می‌شود که مدیر بداند هر محصول چه مقدار ماده و زمان تولید مصرف می‌کند و نرخ هر جزء بر چه مبنایی ثبت شده است. اگر مقدار مصرف یا نرخ خرید قدیمی باشد، نتیجه‌ی محاسبه هم ممکن است با وضعیت امروز کارخانه فاصله داشته باشد.

                برای شروع، اجزای recipe هر محصول را مشخص کنید؛ سپس واحد و مقدار مصرف، پرت ثبت‌شده و نرخ معتبر هر جزء را کنار تاریخ و منبع نرخ نگه دارید. دستمزد، انرژی، تعمیرات، سربار، حمل، مالیات و حاشیه‌ی سود نیز باید جداگانه بررسی شوند.

                یک محاسبه‌گر ساده فقط همان بخش‌هایی را حساب می‌کند که داده‌ی معتبرشان وارد شده است؛ بنابراین خروجی آن لزوماً معادل قیمت فروش یا سود خالص نیست. با به‌روزرسانی منظم نرخ‌ها و ثبت فرض‌ها، می‌توان محدودیت‌های برآورد را هم کنار نتیجه دید.
                """),
            new ArticleSeed(managementCategory.Id, "سیستم‌سازی در کارخانه تیرچه یعنی چه؟", "factory-management-systems", "سیستم‌سازی یعنی کارهای اصلی روش روشن، مسئول مشخص و نشانه‌ی قابل سنجش برای پیگیری داشته باشند.", """
                سیستم‌سازی به معنی اضافه‌کردن فرم و جلسه‌ی بیشتر نیست. یعنی کارهای اصلی کارخانه روش روشن داشته باشند، مسئول هر تصمیم معلوم باشد و مدیر بتواند بفهمد کار طبق انتظار پیش می‌رود یا نیاز به مداخله دارد. اگر همه‌ی پاسخ‌ها فقط نزد مدیر باشند، کوچک‌ترین غیبت او می‌تواند جریان کار را کند کند.

                برای هر فرایند کلیدی سه سؤال را پاسخ دهید: خروجی مورد انتظار چیست؟ چه کسی مسئول انجام و کنترل آن است؟ چه نشانه‌ای می‌گوید کار درست پیش رفته است؟ پاسخ‌های کوتاه و عملی را مستند کنید و در یک بازه‌ی مشخص مرور کنید که آیا روش واقعاً قابل اجراست.

                سیستم پایدار با مشارکت کسانی ساخته می‌شود که کار را انجام می‌دهند. ساده شروع کنید، نتایج را بسنجید و روش‌ها را بهبود دهید. هدف این است که تجربه‌ی افراد به دانشی مشترک تبدیل شود و رشد کارخانه فقط به حضور دائمی مدیر وابسته نماند.
                """)
        };

        foreach (var seed in articles)
        {
            if (db.Query<Article>().Any(item => item.Slug == seed.Slug))
                continue;

            var now = DateTime.UtcNow;
            db.Set<Article>().Add(new Article
            {
                CategoryId = seed.CategoryId,
                Title = seed.Title,
                Slug = seed.Slug,
                Excerpt = seed.Excerpt,
                Body = seed.Body.Trim(),
                AuthorName = "جمال رحیمی‌پور",
                SeoTitle = seed.Title + " | جمال رحیمی‌پور",
                SeoDescription = seed.Excerpt,
                IsPublished = true,
                CreatedAtUtc = now,
                UpdatedAtUtc = now,
                PublishedAtUtc = now
            });
        }

        db.Save();
    }

    private sealed record CategorySeed(ContentCategoryKind Kind, string Name, string Slug, string Description, int SortOrder);
    private sealed record ArticleSeed(int CategoryId, string Title, string Slug, string Excerpt, string Body);
}
