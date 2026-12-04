using Microsoft.AspNetCore.Mvc;
using Services.Content;

namespace RTS.Pages.Public;

public sealed class AboutModel(IRtsContentService contentService) : PublicPageModel
{
    public Entities.PublicContentPage PageContent { get; private set; } = new();
    public IReadOnlyList<string> BodyParagraphs => SplitLines(PageContent.Body);
    public IReadOnlyList<string> Highlights => SplitLines(PageContent.Highlights);

    public IActionResult OnGet()
    {
        var page = contentService.GetPublishedPage("about");
        if (page is null)
            return NotFound();

        PageContent = page;
        ViewData["Title"] = page.Title;
        ViewData["SeoTitle"] = string.IsNullOrWhiteSpace(page.SeoTitle) ? page.Title : page.SeoTitle;
        ViewData["MetaDescription"] = string.IsNullOrWhiteSpace(page.SeoDescription) ? page.Summary : page.SeoDescription;
        ViewData["CanonicalUrl"] = page.SeoCanonicalUrl;
        return Page();
    }

    private static IReadOnlyList<string> SplitLines(string? value) => (value ?? string.Empty)
        .Replace("\r", string.Empty)
        .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
}
