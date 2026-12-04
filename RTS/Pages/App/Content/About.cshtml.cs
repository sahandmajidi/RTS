using Entities;
using Microsoft.AspNetCore.Mvc;
using Services.Content;

namespace RTS.Pages.App.Content;

public sealed class AboutModel(IRtsContentService contentService) : RtsPermissionPageModel
{
    protected override string RequiredPermission => "rts.content.manage";

    [BindProperty]
    public PublicContentPage PageContent { get; set; } = new();

    public IActionResult OnGet()
    {
        var page = contentService.GetPageForManagement("about");
        if (page is null)
            return NotFound();

        PageContent = page;
        return Page();
    }

    public IActionResult OnPostSave()
    {
        PageContent.Slug = "about";
        if (!ModelState.IsValid)
            return Page();

        contentService.SavePage(PageContent);
        TempData["SuccessMessage"] = "صفحه درباره با موفقیت ذخیره شد.";
        return RedirectToPage();
    }
}
