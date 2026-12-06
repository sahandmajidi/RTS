using Entities.Content;

namespace Services.Content;

public interface IRtsCmsService
{
    IReadOnlyList<Article> GetPublishedArticles(string? categorySlug = null, int page = 1, int pageSize = 9);
    IReadOnlyList<Article> GetPublishedArticlesForSitemap();
    int CountPublishedArticles(string? categorySlug = null);
    bool HasPublishedArticles();
    Article? GetPublishedArticle(string slug);
    IReadOnlyList<Article> GetArticlesForManagement(int page = 1, int pageSize = 50);
    int CountArticlesForManagement();
    Article? GetArticleForManagement(int id);
    void SaveArticle(Article article);
    void DeleteArticle(int id);

    IReadOnlyList<ContentCategory> GetCategories(ContentCategoryKind kind, bool activeOnly = true);
    void SaveCategory(ContentCategory category);

    IReadOnlyList<MediaAsset> GetMediaAssets();
    IReadOnlyList<MediaAsset> GetMediaAssetsPage(int page, int pageSize);
    int CountMediaAssets();
    MediaAsset SaveMediaAsset(MediaAsset asset);

    IReadOnlyList<GalleryItem> GetPublishedGalleryItems(string? categorySlug = null, int page = 1, int pageSize = 12);
    int CountPublishedGalleryItems(string? categorySlug = null);
    bool HasPublishedGalleryItems();
    IReadOnlyList<GalleryItem> GetGalleryItemsForManagement(int page = 1, int pageSize = 50);
    int CountGalleryItemsForManagement();
    GalleryItem? GetGalleryItemForManagement(int id);
    void SaveGalleryItem(GalleryItem item);
    void DeleteGalleryItem(int id);
}
