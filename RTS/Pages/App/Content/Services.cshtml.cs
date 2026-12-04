using Entities;
using Microsoft.AspNetCore.Mvc;
using Services.Content;

namespace RTS.Pages.App.Content;

public sealed class ServicesModel(IRtsContentService contentService) : RtsPermissionPageModel
{
    protected override string RequiredPermission => "rts.content.manage";

    [BindProperty]
    public PublicContentPage PageContent { get; set; } = new();

    public IReadOnlyList<ServicePackage> Packages { get; private set; } = [];

    public IActionResult OnGet()
    {
        var page = contentService.GetPageForManagement("services");
        if (page is null)
            return NotFound();

        PageContent = page;
        LoadPackages();
        return Page();
    }

    public IActionResult OnPostSave()
    {
        PageContent.Slug = "services";
        if (!ModelState.IsValid)
        {
            LoadPackages();
            return Page();
        }

        contentService.SavePage(PageContent);
        TempData["SuccessMessage"] = "معرفی خدمات با موفقیت ذخیره شد.";
        return RedirectToPage();
    }

    private void LoadPackages() => Packages = contentService.GetPackagesForManagement();
}
