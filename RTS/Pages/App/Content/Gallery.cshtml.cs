using Entities.Content;
using Microsoft.AspNetCore.Mvc;
using Services.Content;

namespace RTS.Pages.App.Content;

public sealed class GalleryModel(IRtsCmsService cmsService) : RtsPermissionPageModel
{
    protected override string RequiredPermission => "rts.content.manage";

    [BindProperty]
    public GalleryItem Item { get; set; } = new() { IsPublished = false };

    public IReadOnlyList<GalleryItem> Items { get; private set; } = [];
    public IReadOnlyList<ContentCategory> Categories { get; private set; } = [];
    public IReadOnlyList<MediaAsset> MediaAssets { get; private set; } = [];

    public IActionResult OnGet(int? id)
    {
        if (id is not null)
        {
            var item = cmsService.GetGalleryItemForManagement(id.Value);
            if (item is null)
                return NotFound();
            Item = item;
        }
        LoadOptions();
        return Page();
    }

    public IActionResult OnPostSave()
    {
        if (!ModelState.IsValid)
        {
            LoadOptions();
            return Page();
        }

        try
        {
            cmsService.SaveGalleryItem(Item);
            TempData["SuccessMessage"] = "مورد گالری ذخیره شد.";
            return RedirectToPage();
        }
        catch (InvalidOperationException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            LoadOptions();
            return Page();
        }
    }

    public IActionResult OnPostDelete(int id)
    {
        try
        {
            cmsService.DeleteGalleryItem(id);
            TempData["SuccessMessage"] = "مورد گالری حذف شد.";
        }
        catch (InvalidOperationException exception)
        {
            TempData["ErrorMessage"] = exception.Message;
        }
        return RedirectToPage();
    }

    private void LoadOptions()
    {
        Items = cmsService.GetGalleryItemsForManagement();
        Categories = cmsService.GetCategories(ContentCategoryKind.Gallery);
        MediaAssets = cmsService.GetMediaAssets();
    }
}
