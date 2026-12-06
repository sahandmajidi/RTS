using Entities.Content;
using Microsoft.AspNetCore.Mvc;
using Services.Content;

namespace RTS.Pages.App.Content;

public sealed class ArticlesModel(IRtsCmsService cmsService) : RtsPermissionPageModel
{
    private const int PageSize = 50;

    protected override string RequiredPermission => "rts.content.manage";
    public IReadOnlyList<Article> Articles { get; private set; } = [];
    public int PageNumber { get; private set; } = 1;
    public int TotalCount { get; private set; }
    public int PageCount => Math.Max(1, (int)Math.Ceiling(TotalCount / (double)PageSize));

    public void OnGet(int page = 1)
    {
        TotalCount = cmsService.CountArticlesForManagement();
        PageNumber = Math.Clamp(page, 1, PageCount);
        Articles = cmsService.GetArticlesForManagement(PageNumber, PageSize);
    }

    public IActionResult OnPostDelete(int id, int page = 1)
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
        return RedirectToPage(new { page = Math.Max(1, page) });
    }
}
