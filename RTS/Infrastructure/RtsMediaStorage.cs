using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace RTS.Infrastructure;

internal sealed record StoredMediaFile(string FileName, string Url, string ContentType, long SizeBytes);

public sealed class RtsMediaStorage(IWebHostEnvironment environment, IConfiguration configuration, ILogger<RtsMediaStorage> logger)
{
    private const long DefaultMaxUploadBytes = 10 * 1024 * 1024;

    internal async Task<StoredMediaFile> SaveImageAsync(IFormFile file, CancellationToken cancellationToken = default)
    {
        if (file.Length <= 0)
            throw new InvalidDataException("فایل انتخاب‌شده خالی است.");

        var maxUploadBytes = GetMaxUploadBytes();
        if (file.Length > maxUploadBytes)
            throw new InvalidDataException($"حجم تصویر نباید بیشتر از {maxUploadBytes / 1024 / 1024} مگابایت باشد.");

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (extension is not (".jpg" or ".jpeg" or ".png" or ".webp" or ".gif"))
            throw new InvalidDataException("فقط تصویرهای JPG، PNG، WebP یا GIF قابل بارگذاری هستند.");

        var fileName = $"{Guid.NewGuid():N}{extension}";
        var contentType = extension switch
        {
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            ".webp" => "image/webp",
            ".gif" => "image/gif",
            _ => throw new InvalidDataException("قالب تصویر پشتیبانی نمی‌شود.")
        };

        var webRoot = environment.WebRootPath;
        if (string.IsNullOrWhiteSpace(webRoot))
            webRoot = Path.Combine(environment.ContentRootPath, "wwwroot");

        var directory = Path.Combine(webRoot, "uploads", "media");
        Directory.CreateDirectory(directory);
        var destination = Path.Combine(directory, fileName);

        await using var source = file.OpenReadStream();
        var header = new byte[12];
        var headerLength = 0;
        while (headerLength < header.Length)
        {
            var read = await source.ReadAsync(header.AsMemory(headerLength), cancellationToken);
            if (read == 0)
                break;
            headerLength += read;
        }
        if (!MatchesImageSignature(extension, header, headerLength))
            throw new InvalidDataException("محتوای فایل با قالب تصویر اعلام‌شده سازگار نیست.");

        try
        {
            await using var output = new FileStream(destination, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, useAsync: true);
            if (source.CanSeek)
            {
                source.Position = 0;
                await source.CopyToAsync(output, cancellationToken);
            }
            else
            {
                await output.WriteAsync(header.AsMemory(0, headerLength), cancellationToken);
                await source.CopyToAsync(output, cancellationToken);
            }
        }
        catch
        {
            TryDeletePath(destination);
            throw;
        }

        return new StoredMediaFile(fileName, $"/uploads/media/{fileName}", contentType, file.Length);
    }

    internal void DeleteStoredFile(string fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName) || Path.GetFileName(fileName) != fileName)
            return;

        var webRoot = environment.WebRootPath;
        if (string.IsNullOrWhiteSpace(webRoot))
            webRoot = Path.Combine(environment.ContentRootPath, "wwwroot");

        var path = Path.Combine(webRoot, "uploads", "media", fileName);
        TryDeletePath(path);
    }

    private void TryDeletePath(string path)
    {
        try
        {
            if (File.Exists(path))
                File.Delete(path);
        }
        catch (IOException exception)
        {
            logger.LogWarning(exception, "Could not remove a partial media file from {Path}.", path);
        }
        catch (UnauthorizedAccessException exception)
        {
            logger.LogWarning(exception, "Could not remove a partial media file from {Path}.", path);
        }
    }

    private long GetMaxUploadBytes()
    {
        if (!long.TryParse(configuration["MediaStorage:MaxUploadBytes"], out var configured))
            return DefaultMaxUploadBytes;
        return Math.Clamp(configured, 1024 * 1024, 25 * 1024 * 1024);
    }

    private static bool MatchesImageSignature(string extension, byte[] header, int length) => extension switch
    {
        ".jpg" or ".jpeg" => length >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF,
        ".png" => length >= 8 && header.AsSpan(0, 8).SequenceEqual(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A }),
        ".webp" => length >= 12 && header.AsSpan(0, 4).SequenceEqual("RIFF"u8) && header.AsSpan(8, 4).SequenceEqual("WEBP"u8),
        ".gif" => length >= 6 && (header.AsSpan(0, 6).SequenceEqual("GIF87a"u8) || header.AsSpan(0, 6).SequenceEqual("GIF89a"u8)),
        _ => false
    };
}
