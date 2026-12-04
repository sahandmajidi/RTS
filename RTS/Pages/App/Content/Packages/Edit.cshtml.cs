using Entities;
using Microsoft.AspNetCore.Mvc;
using Services.Content;

namespace RTS.Pages.App.Content.Packages;

public sealed class EditModel(IRtsContentService contentService) : RtsPermissionPageModel
{
    protected override string RequiredPermission => "rts.content.manage";

    [BindProperty]
    public ServicePackage Package { get; set; } = new() { IsPublished = true };

    public IActionResult OnGet(int? id)
    {
        if (id is null)
            return Page();

        var package = contentService.GetPackageForManagement(id.Value);
        if (package is null)
            return NotFound();

        Package = package;
        return Page();
    }

    public IActionResult OnPostSave()
    {
        if (!ModelState.IsValid)
            return Page();

        try
        {
            contentService.SavePackage(Package);
            TempData["SuccessMessage"] = "بسته خدمات با موفقیت ذخیره شد.";
            return RedirectToPage("/App/Content/Services");
        }
        catch (InvalidOperationException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            return Page();
        }
    }

    public IActionResult OnPostDelete()
    {
        if (Package.Id <= 0)
            return BadRequest();

        try
        {
            contentService.DeletePackage(Package.Id);
            TempData["SuccessMessage"] = "بسته خدمات حذف شد.";
            return RedirectToPage("/App/Content/Services");
        }
        catch (InvalidOperationException exception)
        {
            TempData["ErrorMessage"] = exception.Message;
            return RedirectToPage("/App/Content/Services");
        }
    }
}
