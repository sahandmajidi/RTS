using System.ComponentModel.DataAnnotations;
using Entities.Common;

namespace Entities.Content;

public sealed class MediaAsset : IEntity
{
    public int Id { get; set; }

    [Required, StringLength(160)]
    public string Title { get; set; } = string.Empty;

    [StringLength(240)]
    public string AltText { get; set; } = string.Empty;

    [Required, StringLength(260)]
    public string FileName { get; set; } = string.Empty;

    [Required, StringLength(500)]
    public string Url { get; set; } = string.Empty;

    [Required, StringLength(80)]
    public string ContentType { get; set; } = string.Empty;

    public long SizeBytes { get; set; }
    public DateTime UploadedAtUtc { get; set; } = DateTime.UtcNow;
}
