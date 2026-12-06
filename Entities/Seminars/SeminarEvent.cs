using System.ComponentModel.DataAnnotations;
using Entities.Common;
using Entities.Content;

namespace Entities.Seminars;

public sealed class SeminarEvent : IEntity
{
    public int Id { get; set; }
    public int? PosterMediaId { get; set; }

    [Required, StringLength(180)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(180), RegularExpression("^[a-z0-9]+(?:-[a-z0-9]+)*$")]
    public string Slug { get; set; } = string.Empty;

    [Required, StringLength(800)]
    public string Summary { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    [StringLength(180)]
    public string Venue { get; set; } = string.Empty;

    [StringLength(100)]
    public string City { get; set; } = string.Empty;

    public DateTime StartsAtUtc { get; set; }
    public DateTime EndsAtUtc { get; set; }
    public DateTime? RegistrationOpensAtUtc { get; set; }
    public DateTime? RegistrationClosesAtUtc { get; set; }

    [Range(1, 20000)]
    public int Capacity { get; set; } = 30;

    public int ReservedSeats { get; set; }
    public SeminarEventStatus Status { get; set; } = SeminarEventStatus.Draft;

    [StringLength(180)]
    public string SeoTitle { get; set; } = string.Empty;

    [StringLength(320)]
    public string SeoDescription { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? PublishedAtUtc { get; set; }

    public MediaAsset? PosterMedia { get; set; }
    public ICollection<SeminarEventSpeaker> Speakers { get; set; } = new List<SeminarEventSpeaker>();
}
