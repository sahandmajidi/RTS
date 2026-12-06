using System.Xml.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Services.Content;
using Services.Seminars;

namespace RTS.Pages;

public sealed class SitemapModel(IRtsContentService contentService, IRtsCmsService cmsService, IRtsSeminarService seminarService) : PageModel
{
    private const string SiteRoot = "https://jamalrahimi.com";

    public IActionResult OnGet()
    {
        XNamespace sitemap = "http://www.sitemaps.org/schemas/sitemap/0.9";
        var urls = new List<XElement>
        {
            SitemapUrl(sitemap, "/", "1.0"),
            SitemapUrl(sitemap, "/about", "0.8"),
            SitemapUrl(sitemap, "/services", "0.9"),
            SitemapUrl(sitemap, "/assessment", "0.8"),
            SitemapUrl(sitemap, "/contact", "0.7"),
            SitemapUrl(sitemap, "/privacy", "0.3"),
            SitemapUrl(sitemap, "/price", "0.7"),
            SitemapUrl(sitemap, "/seminars", "0.7")
        };

        if (cmsService.HasPublishedArticles())
            urls.Add(SitemapUrl(sitemap, "/articles", "0.8"));
        if (cmsService.HasPublishedGalleryItems())
            urls.Add(SitemapUrl(sitemap, "/gallery", "0.6"));

        urls.AddRange(contentService.GetPublishedPackages().Select(package =>
        {
            var url = SitemapUrl(sitemap, $"/services/{Uri.EscapeDataString(package.Slug)}", "0.7");
            url.Add(new XElement(sitemap + "lastmod", package.UpdatedAtUtc.ToString("yyyy-MM-dd")));
            return url;
        }));

        urls.AddRange(cmsService.GetPublishedArticlesForSitemap().Select(article =>
        {
            var url = SitemapUrl(sitemap, $"/articles/{Uri.EscapeDataString(article.Slug)}", "0.7");
            url.Add(new XElement(sitemap + "lastmod", article.UpdatedAtUtc.ToString("yyyy-MM-dd")));
            return url;
        }));

        urls.AddRange(seminarService.GetPublicSeminars().Select(seminar =>
        {
            var url = SitemapUrl(sitemap, $"/seminars/{Uri.EscapeDataString(seminar.Slug)}", "0.7");
            url.Add(new XElement(sitemap + "lastmod", seminar.UpdatedAtUtc.ToString("yyyy-MM-dd")));
            return url;
        }));

        var document = new XDocument(new XElement(sitemap + "urlset", urls));
        return Content(document.ToString(SaveOptions.DisableFormatting), "application/xml; charset=utf-8");
    }

    private static XElement SitemapUrl(XNamespace sitemap, string path, string priority) => new(sitemap + "url",
        new XElement(sitemap + "loc", SiteRoot + path),
        new XElement(sitemap + "changefreq", path is "/" or "/services" ? "monthly" : "yearly"),
        new XElement(sitemap + "priority", priority));
}
