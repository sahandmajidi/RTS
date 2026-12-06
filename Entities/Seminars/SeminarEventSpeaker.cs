using Entities.Common;

namespace Entities.Seminars;

public sealed class SeminarEventSpeaker : IEntity
{
    public int Id { get; set; }
    public int SeminarEventId { get; set; }
    public int SeminarSpeakerId { get; set; }
    public int SortOrder { get; set; }

    public SeminarEvent? SeminarEvent { get; set; }
    public SeminarSpeaker? SeminarSpeaker { get; set; }
}
