using Entities.Content;
using Microsoft.AspNetCore.Mvc;
using RTS.Infrastructure;
using Services.Content;

namespace RTS.Pages.App.Content;

[RequestSizeLimit(27 * 1024 * 1024)]
[RequestFormLimits(MultipartBodyLengthLimit = 27 * 1024 * 1024)]
public sealed class MediaModel(IRtsCmsService cmsService, RtsMediaStorage mediaStorage, ILogger<MediaModel> logger) : RtsPermissionPageModel
{
    private const int PageSize = 40;

    protected override string RequiredPermission => "rts.content.manage";

    [BindProperty]
    public IFormFile? Upload { get; set; }

    [BindProperty]
    public string Title { get; set; } = string.Empty;

    [BindProperty]
    public string AltText { get; set; } = string.Empty;

    [BindProperty(SupportsGet = true)]
    public int PageNumber { get; set; } = 1;

    public IReadOnlyList<MediaAsset> Assets { get; private set; } = [];
    public int TotalAssetCount { get; private set; }
    public int PageCount => Math.Max(1, (int)Math.Ceiling(TotalAssetCount / (double)PageSize));

    public void OnGet() => LoadAssets();

    public async Task<IActionResult> OnPostUploadAsync(CancellationToken cancellationToken)
    {
        if (Upload is null)
            ModelState.AddModelError(nameof(Upload), "یک تصویر انتخاب کنید.");
        if (string.IsNullOrWhiteSpace(Title))
            ModelState.AddModelError(nameof(Title), "عنوان رسانه الزامی است.");
        if (Title?.Length > 160)
            ModelState.AddModelError(nameof(Title), "عنوان نباید بیشتر از ۱۶۰ نویسه باشد.");
        if (string.IsNullOrWhiteSpace(AltText))
            ModelState.AddModelError(nameof(AltText), "برای تصویر متن جایگزین بنویسید.");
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
            logger.LogInformation("Media upload stored as {FileName} with {SizeBytes} bytes.", storedFile.FileName, storedFile.SizeBytes);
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
        catch (OperationCanceledException)
        {
            if (storedFile is not null)
                mediaStorage.DeleteStoredFile(storedFile.FileName);
            throw;
        }
        catch (Exception exception)
        {
            if (storedFile is not null)
                mediaStorage.DeleteStoredFile(storedFile.FileName);
            logger.LogError("Media upload failed with {ExceptionType} for request {RequestId}.",
                exception.GetType().Name, HttpContext.TraceIdentifier);
            ModelState.AddModelError(string.Empty, "بارگذاری تصویر انجام نشد. دوباره تلاش کنید.");
            LoadAssets();
            return Page();
        }
    }

    private void LoadAssets()
    {
        TotalAssetCount = cmsService.CountMediaAssets();
        PageNumber = Math.Clamp(PageNumber, 1, PageCount);
        Assets = cmsService.GetMediaAssetsPage(PageNumber, PageSize);
    }
}
