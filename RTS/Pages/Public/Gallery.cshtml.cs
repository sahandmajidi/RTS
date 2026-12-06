using Entities.Content;
using Microsoft.AspNetCore.Mvc;
using Services.Content;

namespace RTS.Pages.Public;

public sealed class GalleryModel(IRtsCmsService cmsService) : PublicPageModel
{
    public IReadOnlyList<GalleryItem> Items { get; private set; } = [];
    public IReadOnlyList<ContentCategory> Categories { get; private set; } = [];
    public string? SelectedCategory { get; private set; }
    public int CurrentPage { get; private set; }
    public int TotalPages { get; private set; }

    public IActionResult OnGet(string? category, int page = 1)
    {
        SelectedCategory = string.IsNullOrWhiteSpace(category) ? null : category;
        const int pageSize = 12;
        TotalPages = Math.Max(1, (cmsService.CountPublishedGalleryItems(SelectedCategory) + pageSize - 1) / pageSize);
        CurrentPage = Math.Clamp(page, 1, TotalPages);
        Items = cmsService.GetPublishedGalleryItems(SelectedCategory, CurrentPage, pageSize);
        Categories = cmsService.GetCategories(ContentCategoryKind.Gallery);
        ViewData["Title"] = "گالری تجربه‌های صنعت تیرچه";
        ViewData["SeoTitle"] = "گالری کارخانه و صنعت تیرچه | جمال رحیمی‌پور";
        ViewData["MetaDescription"] = "روایت‌های میدانی RTS از تولید تیرچه، کنترل کیفیت، مدیریت کارخانه، منتورینگ و رویدادهای تخصصی صنعت ساختمان.";
        ViewData["CanonicalUrl"] = "https://jamalrahimi.com/gallery";
        return Page();
    }
}
