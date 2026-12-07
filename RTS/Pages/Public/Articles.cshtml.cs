using Entities.Content;
using Microsoft.AspNetCore.Mvc;
using Services.Content;

namespace RTS.Pages.Public;

public sealed class ArticlesModel(IRtsCmsService cmsService) : PublicPageModel
{
    public IReadOnlyList<Article> Articles { get; private set; } = [];
    public IReadOnlyList<ContentCategory> Categories { get; private set; } = [];
    public string? SelectedCategory { get; private set; }
    public int CurrentPage { get; private set; }
    public int TotalPages { get; private set; }

    public IActionResult OnGet(string? category, int page = 1)
    {
        SelectedCategory = string.IsNullOrWhiteSpace(category) ? null : category;
        const int pageSize = 9;
        TotalPages = Math.Max(1, (cmsService.CountPublishedArticles(SelectedCategory) + pageSize - 1) / pageSize);
        CurrentPage = Math.Clamp(page, 1, TotalPages);
        Articles = cmsService.GetPublishedArticles(SelectedCategory, CurrentPage, pageSize);
        Categories = cmsService.GetCategories(ContentCategoryKind.Article);
        ViewData["Title"] = "مقالات مدیریت و تولید کارخانه تیرچه";
        ViewData["SeoTitle"] = "مقالات تیرچه صنعتی | کیفیت، مدیریت و بهای تمام‌شده";
        ViewData["MetaDescription"] = "راهنماهای کاربردی برای مدیران کارخانه‌های تیرچه درباره‌ی کنترل کیفیت تولید، محاسبه بهای تمام‌شده، سیستم‌سازی و برنامه‌ریزی کارخانه.";
        ViewData["CanonicalUrl"] = "https://jamalrahimi.com/articles";
        return Page();
    }
}
