using Entities.Content;
using Microsoft.EntityFrameworkCore;
using Services.Common;
using Services.Common.Caching;

namespace Services.Content;

public sealed class RtsCmsService(IDb db, PublicReadCache publicReadCache) : IRtsCmsService
{
    public IReadOnlyList<Article> GetPublishedArticles(string? categorySlug = null, int page = 1, int pageSize = 9) =>
        publicReadCache.GetOrCreate("published-articles", $"{categorySlug}:{page}:{pageSize}", () => GetPublishedArticlesFromDatabase(categorySlug, page, pageSize))!;

    private IReadOnlyList<Article> GetPublishedArticlesFromDatabase(string? categorySlug, int page, int pageSize)
    {
        IQueryable<Article> query = db.Query<Article>().AsNoTracking()
            .Include(item => item.Category)
            .Include(item => item.FeaturedMedia)
            .Where(item => item.IsPublished && item.PublishedAtUtc != null && item.Category != null && item.Category.IsActive);

        if (!string.IsNullOrWhiteSpace(categorySlug))
            query = query.Where(item => item.Category != null && item.Category.Slug == categorySlug && item.Category.IsActive);

        var safePageSize = Math.Clamp(pageSize, 1, 50);
        var safePage = Math.Clamp(page, 1, int.MaxValue / safePageSize);
        return query.OrderByDescending(item => item.PublishedAtUtc)
            .Skip((safePage - 1) * safePageSize)
            .Take(safePageSize)
            .ToList();
    }

    public int CountPublishedArticles(string? categorySlug = null) =>
        publicReadCache.GetOrCreate("published-articles", $"count:{categorySlug}", () => CountPublishedArticlesFromDatabase(categorySlug));

    private int CountPublishedArticlesFromDatabase(string? categorySlug)
    {
        var query = db.Query<Article>().Where(item => item.IsPublished && item.PublishedAtUtc != null && item.Category != null && item.Category.IsActive);
        if (!string.IsNullOrWhiteSpace(categorySlug))
            query = query.Where(item => item.Category != null && item.Category.Slug == categorySlug);
        return query.Count();
    }

    public IReadOnlyList<Article> GetPublishedArticlesForSitemap() => publicReadCache.GetOrCreate("published-articles", "sitemap", () => db.Query<Article>()
        .AsNoTracking()
        .Where(item => item.IsPublished && item.PublishedAtUtc != null && item.Category != null && item.Category.IsActive)
        .OrderByDescending(item => item.UpdatedAtUtc)
        .ToList())!;

    public bool HasPublishedArticles() => publicReadCache.GetOrCreate("published-articles", "has-published", () => db.Query<Article>()
        .Any(item => item.IsPublished && item.PublishedAtUtc != null && item.Category != null && item.Category.IsActive));

    public Article? GetPublishedArticle(string slug) => publicReadCache.GetOrCreate("published-articles", $"slug:{slug}", () => db.Query<Article>().AsNoTracking()
        .Include(item => item.Category)
        .Include(item => item.FeaturedMedia)
        .SingleOrDefault(item => item.Slug == slug && item.IsPublished && item.PublishedAtUtc != null && item.Category != null && item.Category.IsActive));

    public IReadOnlyList<Article> GetArticlesForManagement(int page = 1, int pageSize = 50)
    {
        var (safePage, safePageSize) = SafePage(page, pageSize, 100);
        return db.Query<Article>()
            .Include(item => item.Category)
            .Include(item => item.FeaturedMedia)
            .OrderByDescending(item => item.UpdatedAtUtc)
            .ThenByDescending(item => item.Id)
            .Skip((safePage - 1) * safePageSize)
            .Take(safePageSize)
            .ToList();
    }

    public int CountArticlesForManagement() => db.Query<Article>().Count();

    public Article? GetArticleForManagement(int id) => db.Query<Article>()
        .Include(item => item.Category)
        .Include(item => item.FeaturedMedia)
        .SingleOrDefault(item => item.Id == id);

    public void SaveArticle(Article article)
    {
        article.Slug = NormalizeSlug(article.Slug);
        if (db.Query<Article>().Any(item => item.Id != article.Id && item.Slug == article.Slug))
            throw new InvalidOperationException("این نشانی برای مقالهٔ دیگری ثبت شده است.");

        if (!db.Query<ContentCategory>().Any(item => item.Id == article.CategoryId && item.Kind == ContentCategoryKind.Article && item.IsActive))
            throw new InvalidOperationException("دسته‌بندی انتخاب‌شده برای مقاله معتبر نیست.");

        if (article.FeaturedMediaId is not null && !db.Query<MediaAsset>().Any(item => item.Id == article.FeaturedMediaId))
            throw new InvalidOperationException("رسانهٔ شاخص انتخاب‌شده پیدا نشد.");

        var stored = article.Id > 0 ? db.Set<Article>().SingleOrDefault(item => item.Id == article.Id) : null;
        if (article.Id > 0 && stored is null)
            throw new InvalidOperationException("مقاله پیدا نشد.");

        var wasPublished = stored?.IsPublished == true;
        var target = stored ?? db.Set<Article>().Add(new Article()).Entity;
        target.CategoryId = article.CategoryId;
        target.FeaturedMediaId = article.FeaturedMediaId;
        target.Title = article.Title.Trim();
        target.Slug = article.Slug;
        target.Excerpt = article.Excerpt.Trim();
        target.Body = article.Body.Trim();
        target.AuthorName = string.IsNullOrWhiteSpace(article.AuthorName) ? "جمال رحیمی" : article.AuthorName.Trim();
        target.SeoTitle = article.SeoTitle.Trim();
        target.SeoDescription = article.SeoDescription.Trim();
        target.IsPublished = article.IsPublished;
        target.UpdatedAtUtc = DateTime.UtcNow;
        if (target.IsPublished)
            target.PublishedAtUtc = wasPublished ? target.PublishedAtUtc ?? DateTime.UtcNow : DateTime.UtcNow;
        else
            target.PublishedAtUtc = null;

        db.Save();
        publicReadCache.Invalidate("published-articles");
    }

    public void DeleteArticle(int id)
    {
        var article = db.Set<Article>().SingleOrDefault(item => item.Id == id)
            ?? throw new InvalidOperationException("مقاله پیدا نشد.");
        db.Set<Article>().Remove(article);
        db.Save();
        publicReadCache.Invalidate("published-articles");
    }

    public IReadOnlyList<ContentCategory> GetCategories(ContentCategoryKind kind, bool activeOnly = true)
    {
        var query = db.Query<ContentCategory>().AsNoTracking().Where(item => item.Kind == kind);
        if (activeOnly)
            query = query.Where(item => item.IsActive);
        return query.OrderBy(item => item.SortOrder).ThenBy(item => item.Name).ToList();
    }

    public void SaveCategory(ContentCategory category)
    {
        if (!Enum.IsDefined(category.Kind))
            throw new InvalidOperationException("نوع دسته‌بندی معتبر نیست.");

        category.Slug = NormalizeSlug(category.Slug);
        if (db.Query<ContentCategory>().Any(item => item.Id != category.Id && item.Kind == category.Kind && item.Slug == category.Slug))
            throw new InvalidOperationException("این نشانی برای دسته‌بندی دیگری استفاده شده است.");

        var stored = category.Id > 0 ? db.Set<ContentCategory>().SingleOrDefault(item => item.Id == category.Id) : null;
        if (category.Id > 0 && stored is null)
            throw new InvalidOperationException("دسته‌بندی پیدا نشد.");

        if (stored is not null && stored.Kind != category.Kind)
            throw new InvalidOperationException("نوع دسته‌بندی پس از ایجاد قابل تغییر نیست.");

        var target = stored ?? db.Set<ContentCategory>().Add(new ContentCategory()).Entity;
        target.Kind = category.Kind;
        target.Name = category.Name.Trim();
        target.Slug = category.Slug;
        target.Description = category.Description.Trim();
        target.SortOrder = category.SortOrder;
        target.IsActive = category.IsActive;
        db.Save();
        publicReadCache.Invalidate("published-articles");
        publicReadCache.Invalidate("published-gallery");
    }

    public IReadOnlyList<MediaAsset> GetMediaAssets() => db.Query<MediaAsset>()
        .AsNoTracking()
        .OrderByDescending(item => item.UploadedAtUtc)
        .ToList();

    public IReadOnlyList<MediaAsset> GetMediaAssetsPage(int page, int pageSize)
    {
        var (safePage, safePageSize) = SafePage(page, pageSize, 100);
        return db.Query<MediaAsset>()
            .AsNoTracking()
            .OrderByDescending(item => item.UploadedAtUtc)
            .ThenByDescending(item => item.Id)
            .Skip((safePage - 1) * safePageSize)
            .Take(safePageSize)
            .ToList();
    }

    public int CountMediaAssets() => db.Query<MediaAsset>().Count();

    public MediaAsset SaveMediaAsset(MediaAsset asset)
    {
        asset.Title = asset.Title.Trim();
        asset.AltText = asset.AltText.Trim();
        asset.UploadedAtUtc = DateTime.UtcNow;
        db.Set<MediaAsset>().Add(asset);
        db.Save();
        return asset;
    }

    public IReadOnlyList<GalleryItem> GetPublishedGalleryItems(string? categorySlug = null, int page = 1, int pageSize = 12) =>
        publicReadCache.GetOrCreate("published-gallery", $"{categorySlug}:{page}:{pageSize}", () => GetPublishedGalleryItemsFromDatabase(categorySlug, page, pageSize))!;

    private IReadOnlyList<GalleryItem> GetPublishedGalleryItemsFromDatabase(string? categorySlug, int page, int pageSize)
    {
        IQueryable<GalleryItem> query = db.Query<GalleryItem>().AsNoTracking()
            .Include(item => item.Category)
            .Include(item => item.MediaAsset)
            .Where(item => item.IsPublished && item.PublishedAtUtc != null && item.Category != null && item.Category.IsActive);

        if (!string.IsNullOrWhiteSpace(categorySlug))
            query = query.Where(item => item.Category != null && item.Category.Slug == categorySlug && item.Category.IsActive);

        var safePageSize = Math.Clamp(pageSize, 1, 50);
        var safePage = Math.Clamp(page, 1, int.MaxValue / safePageSize);
        return query.OrderBy(item => item.SortOrder).ThenByDescending(item => item.PublishedAtUtc)
            .Skip((safePage - 1) * safePageSize)
            .Take(safePageSize)
            .ToList();
    }

    public int CountPublishedGalleryItems(string? categorySlug = null) =>
        publicReadCache.GetOrCreate("published-gallery", $"count:{categorySlug}", () => CountPublishedGalleryItemsFromDatabase(categorySlug));

    private int CountPublishedGalleryItemsFromDatabase(string? categorySlug)
    {
        var query = db.Query<GalleryItem>().Where(item => item.IsPublished && item.PublishedAtUtc != null && item.Category != null && item.Category.IsActive);
        if (!string.IsNullOrWhiteSpace(categorySlug))
            query = query.Where(item => item.Category != null && item.Category.Slug == categorySlug);
        return query.Count();
    }

    public bool HasPublishedGalleryItems() => publicReadCache.GetOrCreate("published-gallery", "has-published", () => db.Query<GalleryItem>()
        .Any(item => item.IsPublished && item.PublishedAtUtc != null && item.Category != null && item.Category.IsActive));

    public IReadOnlyList<GalleryItem> GetGalleryItemsForManagement(int page = 1, int pageSize = 50)
    {
        var (safePage, safePageSize) = SafePage(page, pageSize, 100);
        return db.Query<GalleryItem>()
            .Include(item => item.Category)
            .Include(item => item.MediaAsset)
            .OrderBy(item => item.SortOrder)
            .ThenByDescending(item => item.UpdatedAtUtc)
            .ThenByDescending(item => item.Id)
            .Skip((safePage - 1) * safePageSize)
            .Take(safePageSize)
            .ToList();
    }

    public int CountGalleryItemsForManagement() => db.Query<GalleryItem>().Count();

    public GalleryItem? GetGalleryItemForManagement(int id) => db.Query<GalleryItem>()
        .Include(item => item.Category)
        .Include(item => item.MediaAsset)
        .SingleOrDefault(item => item.Id == id);

    public void SaveGalleryItem(GalleryItem item)
    {
        if (!db.Query<ContentCategory>().Any(category => category.Id == item.CategoryId && category.Kind == ContentCategoryKind.Gallery && category.IsActive))
            throw new InvalidOperationException("دسته‌بندی انتخاب‌شده برای گالری معتبر نیست.");
        if (!db.Query<MediaAsset>().Any(asset => asset.Id == item.MediaAssetId))
            throw new InvalidOperationException("تصویر انتخاب‌شده در کتابخانهٔ رسانه پیدا نشد.");

        var stored = item.Id > 0 ? db.Set<GalleryItem>().SingleOrDefault(existing => existing.Id == item.Id) : null;
        if (item.Id > 0 && stored is null)
            throw new InvalidOperationException("مورد گالری پیدا نشد.");

        var wasPublished = stored?.IsPublished == true;
        var target = stored ?? db.Set<GalleryItem>().Add(new GalleryItem()).Entity;
        target.CategoryId = item.CategoryId;
        target.MediaAssetId = item.MediaAssetId;
        target.Title = item.Title.Trim();
        target.Caption = item.Caption.Trim();
        target.SortOrder = item.SortOrder;
        target.IsPublished = item.IsPublished;
        target.UpdatedAtUtc = DateTime.UtcNow;
        target.PublishedAtUtc = target.IsPublished
            ? wasPublished ? target.PublishedAtUtc ?? DateTime.UtcNow : DateTime.UtcNow
            : null;
        db.Save();
        publicReadCache.Invalidate("published-gallery");
    }

    public void DeleteGalleryItem(int id)
    {
        var item = db.Set<GalleryItem>().SingleOrDefault(existing => existing.Id == id)
            ?? throw new InvalidOperationException("مورد گالری پیدا نشد.");
        db.Set<GalleryItem>().Remove(item);
        db.Save();
        publicReadCache.Invalidate("published-gallery");
    }

    private static string NormalizeSlug(string slug) => slug.Trim().ToLowerInvariant();

    private static (int Page, int PageSize) SafePage(int page, int pageSize, int maxPageSize)
    {
        var safePageSize = Math.Clamp(pageSize, 1, maxPageSize);
        var safePage = Math.Clamp(page, 1, int.MaxValue / safePageSize);
        return (safePage, safePageSize);
    }
}
