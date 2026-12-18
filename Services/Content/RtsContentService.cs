using Entities;
using Microsoft.EntityFrameworkCore;
using Services.Common;
using Services.Common.Caching;

namespace Services.Content;

public sealed class RtsContentService(IDb db, PublicReadCache publicReadCache) : IRtsContentService
{
    public PublicContentPage? GetPublishedPage(string slug) => publicReadCache.GetOrCreate("content-pages", slug, () =>
        db.Query<PublicContentPage>().AsNoTracking()
            .SingleOrDefault(item => item.Slug == slug && item.IsPublished));

    public PublicContentPage? GetPageForManagement(string slug) => db.Query<PublicContentPage>()
        .SingleOrDefault(item => item.Slug == slug);

    public IReadOnlyList<ServicePackage> GetPublishedPackages() => publicReadCache.GetOrCreate("service-packages", "published", () => db.Query<ServicePackage>()
        .AsNoTracking()
        .Where(item => item.IsPublished)
        .OrderBy(item => item.SortOrder)
        .ThenBy(item => item.Id)
        .ToList())!;

    public IReadOnlyList<ServicePackage> GetPackagesForManagement() => db.Query<ServicePackage>()
        .OrderBy(item => item.SortOrder)
        .ThenBy(item => item.Id)
        .ToList();

    public ServicePackage? GetPublishedPackage(string slug) => publicReadCache.GetOrCreate("service-packages", $"slug:{slug}", () => db.Query<ServicePackage>()
        .AsNoTracking()
        .SingleOrDefault(item => item.Slug == slug && item.IsPublished));

    public ServicePackage? GetPackageForManagement(int id) => db.Query<ServicePackage>()
        .SingleOrDefault(item => item.Id == id);

    public void SavePage(PublicContentPage page)
    {
        var stored = db.Set<PublicContentPage>().SingleOrDefault(item => item.Slug == page.Slug);
        if (stored is null)
        {
            page.Id = 0;
            page.UpdatedAtUtc = DateTime.UtcNow;
            db.Set<PublicContentPage>().Add(page);
        }
        else
        {
            stored.Title = page.Title;
            stored.Heading = page.Heading;
            stored.Summary = page.Summary;
            stored.Body = page.Body;
            stored.Highlights = page.Highlights;
            stored.SeoTitle = page.SeoTitle;
            stored.SeoDescription = page.SeoDescription;
            stored.SeoCanonicalUrl = page.SeoCanonicalUrl;
            stored.IsPublished = page.IsPublished;
            stored.UpdatedAtUtc = DateTime.UtcNow;
        }

        db.Save();
        publicReadCache.Invalidate("content-pages");
    }

    public void SavePackage(ServicePackage package)
    {
        var normalizedSlug = package.Slug.Trim().ToLowerInvariant();
        if (db.Query<ServicePackage>().Any(item => item.Slug == normalizedSlug && item.Id != package.Id))
            throw new InvalidOperationException("این نشانی برای یک خدمت دیگر استفاده شده است.");

        var stored = package.Id > 0
            ? db.Set<ServicePackage>().SingleOrDefault(item => item.Id == package.Id)
            : null;

        if (package.Id > 0 && stored is null)
            throw new InvalidOperationException("بستهٔ خدمات پیدا نشد.");

        var target = stored ?? db.Set<ServicePackage>().Add(new ServicePackage()).Entity;
        target.Slug = normalizedSlug;
        target.Title = package.Title.Trim();
        target.Eyebrow = package.Eyebrow.Trim();
        target.Icon = string.IsNullOrWhiteSpace(package.Icon) ? "◈" : package.Icon.Trim();
        target.Summary = package.Summary.Trim();
        target.Description = package.Description.Trim();
        target.Duration = package.Duration.Trim();
        target.Highlights = package.Highlights;
        target.CallToAction = string.IsNullOrWhiteSpace(package.CallToAction) ? "درخواست مشاوره" : package.CallToAction.Trim();
        target.SortOrder = package.SortOrder;
        target.IsPublished = package.IsPublished;
        target.SeoTitle = package.SeoTitle.Trim();
        target.SeoDescription = package.SeoDescription.Trim();
        target.SeoCanonicalUrl = package.SeoCanonicalUrl.Trim();
        target.UpdatedAtUtc = DateTime.UtcNow;
        db.Save();
        publicReadCache.Invalidate("service-packages");
    }

    public void DeletePackage(int id)
    {
        var package = db.Set<ServicePackage>().SingleOrDefault(item => item.Id == id);
        if (package is null)
            throw new InvalidOperationException("بستهٔ خدمات پیدا نشد.");

        db.Set<ServicePackage>().Remove(package);
        db.Save();
        publicReadCache.Invalidate("service-packages");
    }
}
