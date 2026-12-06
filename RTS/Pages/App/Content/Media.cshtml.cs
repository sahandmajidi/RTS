using Entities.Content;
using Microsoft.AspNetCore.Mvc;
using RTS.Infrastructure;
using Services.Content;

namespace RTS.Pages.App.Content;

[RequestSizeLimit(12 * 1024 * 1024)]
public sealed class MediaModel(IRtsCmsService cmsService, RtsMediaStorage mediaStorage) : RtsPermissionPageModel
{
    protected override string RequiredPermission => "rts.content.manage";

    [BindProperty]
    public IFormFile? Upload { get; set; }

    [BindProperty]
    public string Title { get; set; } = string.Empty;

    [BindProperty]
    public string AltText { get; set; } = string.Empty;

    public IReadOnlyList<MediaAsset> Assets { get; private set; } = [];

    public void OnGet() => LoadAssets();

    public async Task<IActionResult> OnPostUploadAsync(CancellationToken cancellationToken)
    {
        if (Upload is null)
            ModelState.AddModelError(nameof(Upload), "یک تصویر انتخاب کنید.");
        if (string.IsNullOrWhiteSpace(Title))
            ModelState.AddModelError(nameof(Title), "عنوان رسانه الزامی است.");
        if (Title?.Length > 160)
            ModelState.AddModelError(nameof(Title), "عنوان نباید بیشتر از ۱۶۰ نویسه باشد.");
        if (AltText?.Length > 240)
            ModelState.AddModelError(nameof(AltText), "متن جایگزین نباید بیشتر از ۲۴۰ نویسه باشد.");

        if (!ModelState.IsValid)
        {
            LoadAssets();
            return Page();
        }

        StoredMediaFile? storedFile = null;
        try
        {
            storedFile = await mediaStorage.SaveImageAsync(Upload!, cancellationToken);
            cmsService.SaveMediaAsset(new MediaAsset
            {
                Title = Title!.Trim(),
                AltText = AltText?.Trim() ?? string.Empty,
                FileName = storedFile.FileName,
                Url = storedFile.Url,
                ContentType = storedFile.ContentType,
                SizeBytes = storedFile.SizeBytes
            });
            TempData["SuccessMessage"] = "تصویر به کتابخانه رسانه افزوده شد.";
            return RedirectToPage();
        }
        catch (InvalidDataException exception)
        {
            if (storedFile is not null)
                mediaStorage.DeleteStoredFile(storedFile.FileName);
            ModelState.AddModelError(nameof(Upload), exception.Message);
            LoadAssets();
            return Page();
        }
        catch (InvalidOperationException exception)
        {
            if (storedFile is not null)
                mediaStorage.DeleteStoredFile(storedFile.FileName);
            ModelState.AddModelError(string.Empty, exception.Message);
            LoadAssets();
            return Page();
        }
    }

    private void LoadAssets() => Assets = cmsService.GetMediaAssets();
}
