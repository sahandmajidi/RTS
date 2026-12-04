using Entities;

namespace Services.Content;

public interface IRtsContentService
{
    PublicContentPage? GetPublishedPage(string slug);
    PublicContentPage? GetPageForManagement(string slug);
    IReadOnlyList<ServicePackage> GetPublishedPackages();
    IReadOnlyList<ServicePackage> GetPackagesForManagement();
    ServicePackage? GetPublishedPackage(string slug);
    ServicePackage? GetPackageForManagement(int id);
    void SavePage(PublicContentPage page);
    void SavePackage(ServicePackage package);
    void DeletePackage(int id);
}
