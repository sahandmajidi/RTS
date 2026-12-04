using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Services.Content;

namespace RTS.Pages.Public.Services;

public sealed class DetailsModel(IRtsContentService contentService) : PageModel
{
    public Entities.ServicePackage Package { get; private set; } = new();
    public IReadOnlyList<string> DescriptionParagraphs => SplitLines(Package.Description);
    public IReadOnlyList<string> Highlights => SplitLines(Package.Highlights);

    public IActionResult OnGet(string slug)
    {
        var package = contentService.GetPublishedPackage(slug);
        if (package is null)
            return NotFound();

        Package = package;
        ViewData["Title"] = package.Title;
        ViewData["SeoTitle"] = string.IsNullOrWhiteSpace(package.SeoTitle) ? package.Title : package.SeoTitle;
        ViewData["MetaDescription"] = string.IsNullOrWhiteSpace(package.SeoDescription) ? package.Summary : package.SeoDescription;
        ViewData["CanonicalUrl"] = package.SeoCanonicalUrl;
        return Page();
    }

    private static IReadOnlyList<string> SplitLines(string? value) => (value ?? string.Empty)
        .Replace("\r", string.Empty)
        .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
}
