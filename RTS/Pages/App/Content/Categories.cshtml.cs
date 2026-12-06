using Entities.Content;
using Microsoft.AspNetCore.Mvc;
using Services.Content;

namespace RTS.Pages.App.Content;

public sealed class CategoriesModel(IRtsCmsService cmsService) : RtsPermissionPageModel
{
    protected override string RequiredPermission => "rts.content.manage";

    [BindProperty]
    public ContentCategory Category { get; set; } = new() { IsActive = true };

    public IReadOnlyList<ContentCategory> Categories { get; private set; } = [];

    public void OnGet() => LoadCategories();

    public IActionResult OnPostSave()
    {
        if (!ModelState.IsValid)
        {
            LoadCategories();
            return Page();
        }

        try
        {
            cmsService.SaveCategory(Category);
            TempData["SuccessMessage"] = "دسته‌بندی ذخیره شد.";
            return RedirectToPage();
        }
        catch (InvalidOperationException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            LoadCategories();
            return Page();
        }
    }

    public IActionResult OnPostEdit(int id)
    {
        var category = cmsService.GetCategories(ContentCategoryKind.Article, activeOnly: false)
            .Concat(cmsService.GetCategories(ContentCategoryKind.Gallery, activeOnly: false))
            .SingleOrDefault(item => item.Id == id);
        if (category is null)
            return NotFound();

        Category = category;
        LoadCategories();
        return Page();
    }

    private void LoadCategories() => Categories = cmsService.GetCategories(ContentCategoryKind.Article, activeOnly: false)
        .Concat(cmsService.GetCategories(ContentCategoryKind.Gallery, activeOnly: false))
        .OrderBy(item => item.Kind)
        .ThenBy(item => item.SortOrder)
        .ToList();
}
