using System.Globalization;
using System.Xml.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Services.Content;
using Services.Seminars;

namespace RTS.Pages;

public sealed class SitemapModel(
    IRtsContentService contentService,
    IRtsCmsService cmsService,
    IRtsSeminarService seminarService) : PageModel
{
    private const string SiteRoot = "https://jamalrahimi.com";

    public IActionResult OnGet()
    {
        XNamespace sitemap = "http://www.sitemaps.org/schemas/sitemap/0.9";
        var urls = new List<XElement>
        {
            SitemapUrl(sitemap, "/"),
            SitemapUrl(sitemap, "/assessment"),
            SitemapUrl(sitemap, "/contact"),
            SitemapUrl(sitemap, "/privacy"),
            SitemapUrl(sitemap, "/price"),
            SitemapUrl(sitemap, "/seminars")
        };

        var aboutPage = contentService.GetPublishedPage("about");
        if (aboutPage is not null)
            AddCanonicalUrl(urls, sitemap, aboutPage.SeoCanonicalUrl, "/about", aboutPage.UpdatedAtUtc);

        var servicesPage = contentService.GetPublishedPage("services");
        if (servicesPage is not null)
            AddCanonicalUrl(urls, sitemap, servicesPage.SeoCanonicalUrl, "/services", servicesPage.UpdatedAtUtc);

        if (cmsService.HasPublishedArticles())
            urls.Add(SitemapUrl(sitemap, "/articles"));
        if (cmsService.HasPublishedGalleryItems())
            urls.Add(SitemapUrl(sitemap, "/gallery"));

        foreach (var package in contentService.GetPublishedPackages())
        {
            var path = $"/services/{Uri.EscapeDataString(package.Slug)}";
            AddCanonicalUrl(urls, sitemap, package.SeoCanonicalUrl, path, package.UpdatedAtUtc);
        }

        foreach (var article in cmsService.GetPublishedArticlesForSitemap())
        {
            var path = $"/articles/{Uri.EscapeDataString(article.Slug)}";
            urls.Add(SitemapUrl(sitemap, path, article.UpdatedAtUtc));
        }

        foreach (var seminar in seminarService.GetPublicSeminars())
        {
            var path = $"/seminars/{Uri.EscapeDataString(seminar.Slug)}";
            urls.Add(SitemapUrl(sitemap, path, seminar.UpdatedAtUtc));
        }

        var distinctUrls = urls
            .GroupBy(url => (string)url.Element(sitemap + "loc")!, StringComparer.OrdinalIgnoreCase)
            .Select(group => group.First());
        var document = new XDocument(new XElement(sitemap + "urlset", distinctUrls));
        return Content(document.ToString(SaveOptions.DisableFormatting), "application/xml; charset=utf-8");
    }

    private static void AddCanonicalUrl(List<XElement> urls, XNamespace sitemap, string? canonicalUrl, string fallbackPath, DateTime updatedAtUtc)
    {
        var canonical = ResolveSiteCanonical(canonicalUrl, fallbackPath);
        if (canonical is not null)
            urls.Add(SitemapUrl(sitemap, canonical, updatedAtUtc));
    }

    private static string? ResolveSiteCanonical(string? canonicalUrl, string fallbackPath)
    {
        if (string.IsNullOrWhiteSpace(canonicalUrl))
            return SiteRoot + fallbackPath;

        if (!Uri.TryCreate(canonicalUrl, UriKind.Absolute, out var canonical) ||
            !string.Equals(canonical.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase) ||
            !string.Equals(canonical.Host, "jamalrahimi.com", StringComparison.OrdinalIgnoreCase) ||
            !canonical.IsDefaultPort ||
            !string.IsNullOrEmpty(canonical.Query) ||
            !string.IsNullOrEmpty(canonical.Fragment))
            return null;

        return canonical.AbsoluteUri.TrimEnd('/').Equals(SiteRoot, StringComparison.OrdinalIgnoreCase)
            ? SiteRoot + "/"
            : canonical.AbsoluteUri;
    }

    private static XElement SitemapUrl(XNamespace sitemap, string pathOrAbsoluteUrl, DateTime? lastModifiedUtc = null)
    {
        var location = Uri.TryCreate(pathOrAbsoluteUrl, UriKind.Absolute, out var absolute)
            ? absolute.AbsoluteUri
            : SiteRoot + pathOrAbsoluteUrl;
        var url = new XElement(sitemap + "url", new XElement(sitemap + "loc", location));
        if (lastModifiedUtc is not null)
            url.Add(new XElement(sitemap + "lastmod", lastModifiedUtc.Value.ToUniversalTime().ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)));
        return url;
    }
}
