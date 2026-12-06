using System.ComponentModel.DataAnnotations;
using Entities.Common;
using Entities.Content;

namespace Entities.Seminars;

public sealed class SeminarSpeaker : IEntity
{
    public int Id { get; set; }
    public int? PhotoMediaId { get; set; }

    [Required, StringLength(160)]
    public string Name { get; set; } = string.Empty;

    [StringLength(180)]
    public string JobTitle { get; set; } = string.Empty;

    [StringLength(800)]
    public string Bio { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public MediaAsset? PhotoMedia { get; set; }
}
