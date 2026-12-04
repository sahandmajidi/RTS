using Entities;
using Services.Common;

namespace RTS.Infrastructure;

public static class RtsContentSeeder
{
    public static void Seed(IDb db)
    {
        SeedPage(db, new PublicContentPage
        {
            Slug = "about",
            Title = "درباره مهندس جمال رحیمی",
            Heading = "از دل کارخانه، برای ساختن سیستم.",
            Summary = "تجربه جمال رحیمی از کف تولید و مدیریت کارخانه آمده است؛ تجربه‌ای برای مدیرانی که می‌خواهند کیفیت، نظم و سودآوری را هم‌زمان بسازند.",
            Body = "هدف این مسیر، آموزش تئوری جدا از واقعیت کارخانه نیست. مسئله واقعی، داده واقعی و تصمیم قابل اجرا کنار هم قرار می‌گیرند تا کارخانه از فردمحوری به فرآیندمحوری حرکت کند.\n\nدر RTS استانداردسازی، سیستم‌سازی و سودآوری به‌عنوان یک مسیر پیوسته دیده می‌شوند؛ از کیفیت محصول تا رشد پایدار کسب‌وکار.",
            Highlights = "استانداردسازی محصول و کنترل کیفیت تولید\nسازمان‌دهی، سیستم‌سازی و پایش عملکرد\nمحاسبه بهای تمام‌شده و تصمیم‌گیری سودآور\nشناخت چالش‌های واقعی کارخانه‌داران و تیم تولید",
            SeoTitle = "درباره جمال رحیمی | منتور تخصصی صنعت تیرچه",
            SeoDescription = "با تجربه و رویکرد جمال رحیمی در منتوری تخصصی، استانداردسازی و سیستم‌سازی کارخانه‌های تیرچه آشنا شوید.",
            SeoCanonicalUrl = "https://jamalrahimi.com/about",
            IsPublished = true
        });

        SeedPage(db, new PublicContentPage
        {
            Slug = "services",
            Title = "خدمات منتوری RTS",
            Heading = "برای هر مرحله از رشد، یک مسیر روشن.",
            Summary = "همراهی تخصصی برای کارخانه‌دارانی که به دنبال استانداردسازی، سیستم‌سازی و سودآوری قابل اندازه‌گیری هستند.",
            Body = "مسیر همکاری بعد از شناخت وضعیت فعلی، هدف و ظرفیت کارخانه انتخاب می‌شود. بسته‌های زیر نقطه شروع گفت‌وگو هستند و جزئیات همکاری با شرایط هر مجموعه تنظیم می‌شود.",
            Highlights = string.Empty,
            SeoTitle = "خدمات منتوری و استانداردسازی کارخانه | RTS",
            SeoDescription = "مسیرهای تیرچه استار، استانداردسازی ۹۰ روزه و تیرچه پلاس برای توسعه کارخانه‌های تیرچه‌سازی.",
            SeoCanonicalUrl = "https://jamalrahimi.com/services",
            IsPublished = true
        });

        SeedPackage(db, new ServicePackage
        {
            Slug = "tirche-star",
            Title = "تیرچه استار",
            Eyebrow = "منتوری کسب‌وکار",
            Icon = "◈",
            Summary = "مسیر منتوری برای مدیرانی که می‌خواهند کارخانه را از تصمیم‌های روزمره به یک سیستم قابل پایش تبدیل کنند.",
            Description = "در این مسیر، وضعیت فعلی کارخانه و اولویت‌های مدیر بررسی می‌شود؛ سپس برای سیستم‌سازی، بهبود تصمیم‌گیری و رشد پایدار، برنامه‌ای متناسب با مجموعه تنظیم می‌شود.",
            Duration = "۱۵۰ روز",
            Highlights = "شناخت وضعیت و اولویت‌های کارخانه\nتعریف شاخص‌ها و مسئولیت‌های کلیدی\nهمراهی منتور در مسیر اجرای تغییرات",
            CallToAction = "درخواست جلسه منتورینگ",
            SortOrder = 10,
            IsPublished = true,
            SeoTitle = "تیرچه استار | منتوری کسب‌وکار کارخانه‌های تیرچه",
            SeoDescription = "منتوری ۱۵۰ روزه برای سیستم‌سازی، تصمیم‌گیری بهتر و رشد پایدار کارخانه‌های تیرچه.",
            SeoCanonicalUrl = "https://jamalrahimi.com/services/tirche-star"
        });

        SeedPackage(db, new ServicePackage
        {
            Slug = "standardization-90",
            Title = "استانداردسازی ۹۰ روزه",
            Eyebrow = "محصول و فرایند",
            Icon = "▤",
            Summary = "آماده‌سازی و همراهی عملی برای بهبود استاندارد محصول و نظم فرایند تولید.",
            Description = "این مسیر بر شناخت وضعیت تولید، کنترل کیفیت و آماده‌سازی فرایندها تمرکز دارد. برنامه اجرایی با توجه به وضعیت کارخانه و نیازهای واقعی آن تنظیم می‌شود.",
            Duration = "۹۰ روز",
            Highlights = "بررسی مواد اولیه و فرایند تولید\nتقویت کنترل کیفیت محصول\nتعریف اولویت‌های بهبود و پیگیری اجرا",
            CallToAction = "درخواست ارزیابی حضوری",
            SortOrder = 20,
            IsPublished = true,
            SeoTitle = "استانداردسازی ۹۰ روزه کارخانه تیرچه | RTS",
            SeoDescription = "همراهی عملی برای بهبود استاندارد محصول، کنترل کیفیت و نظم فرایند تولید کارخانه تیرچه.",
            SeoCanonicalUrl = "https://jamalrahimi.com/services/standardization-90"
        });

        SeedPackage(db, new ServicePackage
        {
            Slug = "tirche-plus",
            Title = "تیرچه پلاس",
            Eyebrow = "استانداردسازی و کسب‌وکار",
            Icon = "✦",
            Summary = "ترکیبی از مسیر استانداردسازی و منتوری برای توسعه هم‌زمان محصول و سازمان.",
            Description = "تیرچه پلاس برای کارخانه‌هایی طراحی شده که می‌خواهند در کنار بهبود محصول و فرایند تولید، ساختار مدیریتی و مسیر رشد کسب‌وکار را هم توسعه دهند.",
            Duration = "برنامه متناسب با کارخانه",
            Highlights = "بررسی شرایط محصول و سازمان\nتعیین اولویت‌های استانداردسازی\nطراحی مسیر سیستم‌سازی و رشد کسب‌وکار",
            CallToAction = "مشاوره رایگان درباره همکاری",
            SortOrder = 30,
            IsPublished = true,
            SeoTitle = "تیرچه پلاس | مسیر یکپارچه رشد کارخانه",
            SeoDescription = "ترکیب استانداردسازی و منتوری کسب‌وکار برای کارخانه‌هایی که به دنبال توسعه یکپارچه‌اند.",
            SeoCanonicalUrl = "https://jamalrahimi.com/services/tirche-plus"
        });

        db.Save();
    }

    private static void SeedPage(IDb db, PublicContentPage page)
    {
        if (!db.Set<PublicContentPage>().Any(item => item.Slug == page.Slug))
            db.Set<PublicContentPage>().Add(page);
    }

    private static void SeedPackage(IDb db, ServicePackage package)
    {
        if (!db.Set<ServicePackage>().Any(item => item.Slug == package.Slug))
            db.Set<ServicePackage>().Add(package);
    }
}
