using Entities.Content;
using Microsoft.AspNetCore.Mvc;
using Services.Content;

namespace RTS.Pages.App.Content.Articles;

public sealed class EditModel(IRtsCmsService cmsService) : RtsPermissionPageModel
{
    protected override string RequiredPermission => "rts.content.manage";

    [BindProperty]
    public Article Article { get; set; } = new() { IsPublished = false };

    public IReadOnlyList<ContentCategory> Categories { get; private set; } = [];
    public IReadOnlyList<MediaAsset> MediaAssets { get; private set; } = [];

    public IActionResult OnGet(int? id)
    {
        if (id is not null)
        {
            var article = cmsService.GetArticleForManagement(id.Value);
            if (article is null)
                return NotFound();
            Article = article;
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
            cmsService.SaveArticle(Article);
            TempData["SuccessMessage"] = "مقاله ذخیره شد.";
            return RedirectToPage("/App/Content/Articles");
        }
        catch (InvalidOperationException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            LoadOptions();
            return Page();
        }
    }

    private void LoadOptions()
    {
        Categories = cmsService.GetCategories(ContentCategoryKind.Article);
        MediaAssets = cmsService.GetMediaAssets();
    }
}
