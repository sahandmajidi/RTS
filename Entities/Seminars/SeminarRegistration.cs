using System.ComponentModel.DataAnnotations;
using Entities.Common;

namespace Entities.Seminars;

public sealed class SeminarRegistration : IEntity
{
    public int Id { get; set; }
    public int SeminarEventId { get; set; }

    [Required, StringLength(24)]
    public string TrackingCode { get; set; } = string.Empty;

    [Required, StringLength(160)]
    public string ContactName { get; set; } = string.Empty;

    [Required, StringLength(30)]
    public string Phone { get; set; } = string.Empty;

    [Required, StringLength(30)]
    public string NormalizedPhone { get; set; } = string.Empty;

    [StringLength(100)]
    public string City { get; set; } = string.Empty;

    [StringLength(160)]
    public string Company { get; set; } = string.Empty;

    [StringLength(120)]
    public string JobTitle { get; set; } = string.Empty;

    [StringLength(1000)]
    public string Notes { get; set; } = string.Empty;

    public SeminarRegistrationStatus Status { get; set; } = SeminarRegistrationStatus.Pending;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? StatusChangedAtUtc { get; set; }

    public SeminarEvent? SeminarEvent { get; set; }
}
