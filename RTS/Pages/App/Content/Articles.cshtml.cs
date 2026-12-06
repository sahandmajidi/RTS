using Entities.Content;
using Microsoft.AspNetCore.Mvc;
using Services.Content;

namespace RTS.Pages.App.Content;

public sealed class ArticlesModel(IRtsCmsService cmsService) : RtsPermissionPageModel
{
    protected override string RequiredPermission => "rts.content.manage";
    public IReadOnlyList<Article> Articles { get; private set; } = [];

    public void OnGet() => Articles = cmsService.GetArticlesForManagement();

    public IActionResult OnPostDelete(int id)
    {
        try
        {
            cmsService.DeleteArticle(id);
            TempData["SuccessMessage"] = "مقاله حذف شد.";
        }
        catch (InvalidOperationException exception)
        {
            TempData["ErrorMessage"] = exception.Message;
        }
        return RedirectToPage();
    }
}
