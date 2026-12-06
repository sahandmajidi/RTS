using Entities.Content;
using Microsoft.AspNetCore.Mvc;
using Services.Content;

namespace RTS.Pages.App.Content;

public sealed class GalleryModel(IRtsCmsService cmsService) : RtsPermissionPageModel
{
    private const int PageSize = 50;

    protected override string RequiredPermission => "rts.content.manage";

    [BindProperty]
    public GalleryItem Item { get; set; } = new() { IsPublished = false };

    public IReadOnlyList<GalleryItem> Items { get; private set; } = [];
    public IReadOnlyList<ContentCategory> Categories { get; private set; } = [];
    public IReadOnlyList<MediaAsset> MediaAssets { get; private set; } = [];
    public int PageNumber { get; private set; } = 1;
    public int TotalItemCount { get; private set; }
    public int PageCount => Math.Max(1, (int)Math.Ceiling(TotalItemCount / (double)PageSize));

    public IActionResult OnGet(int? id, int page = 1)
    {
        if (id is not null)
        {
            var item = cmsService.GetGalleryItemForManagement(id.Value);
            if (item is null)
                return NotFound();
            Item = item;
        }
        LoadOptions(page);
        return Page();
    }

    public IActionResult OnPostSave(int page = 1)
    {
        if (!ModelState.IsValid)
        {
            LoadOptions(page);
            return Page();
        }

        try
        {
            cmsService.SaveGalleryItem(Item);
            TempData["SuccessMessage"] = "مورد گالری ذخیره شد.";
            return RedirectToPage(new { page = Math.Max(1, page) });
        }
        catch (InvalidOperationException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            LoadOptions(page);
            return Page();
        }
    }

    public IActionResult OnPostDelete(int id, int page = 1)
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
        return RedirectToPage(new { page = Math.Max(1, page) });
    }

    private void LoadOptions(int page = 1)
    {
        TotalItemCount = cmsService.CountGalleryItemsForManagement();
        PageNumber = Math.Clamp(page, 1, PageCount);
        Items = cmsService.GetGalleryItemsForManagement(PageNumber, PageSize);
        Categories = cmsService.GetCategories(ContentCategoryKind.Gallery);
        MediaAssets = cmsService.GetMediaAssets();
    }
}
