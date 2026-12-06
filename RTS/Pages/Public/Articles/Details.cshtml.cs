using Entities.Content;
using Microsoft.AspNetCore.Mvc;
using Services.Content;

namespace RTS.Pages.Public.Articles;

public sealed class DetailsModel(IRtsCmsService cmsService) : PublicPageModel
{
    public Article Article { get; private set; } = new();
    public IReadOnlyList<string> BodyParagraphs => (Article.Body ?? string.Empty)
        .Replace("\r", string.Empty)
        .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    public IActionResult OnGet(string slug)
    {
        var article = cmsService.GetPublishedArticle(slug);
        if (article is null)
            return NotFound();

        Article = article;
        var title = string.IsNullOrWhiteSpace(article.SeoTitle) ? article.Title + " | جمال رحیمی‌پور" : article.SeoTitle;
        var description = string.IsNullOrWhiteSpace(article.SeoDescription) ? article.Excerpt : article.SeoDescription;
        var canonical = $"https://jamalrahimi.com/articles/{Uri.EscapeDataString(article.Slug)}";
        ViewData["Title"] = article.Title;
        ViewData["SeoTitle"] = title;
        ViewData["MetaDescription"] = description;
        ViewData["CanonicalUrl"] = canonical;
        ViewData["OgType"] = "article";
        if (article.FeaturedMedia is not null)
            ViewData["OgImage"] = "https://jamalrahimi.com" + article.FeaturedMedia.Url;
        var articleSchema = new Dictionary<string, object>
        {
            ["@type"] = "Article",
            ["headline"] = article.Title,
            ["description"] = description,
            ["datePublished"] = article.PublishedAtUtc?.ToString("O") ?? string.Empty,
            ["dateModified"] = article.UpdatedAtUtc.ToString("O"),
            ["author"] = new Dictionary<string, string> { ["@type"] = "Person", ["name"] = article.AuthorName },
            ["mainEntityOfPage"] = canonical,
            ["inLanguage"] = "fa-IR"
        };
        if (article.FeaturedMedia is not null)
            articleSchema["image"] = "https://jamalrahimi.com" + article.FeaturedMedia.Url;
        ViewData["StructuredData"] = articleSchema;
        return Page();
    }
}
