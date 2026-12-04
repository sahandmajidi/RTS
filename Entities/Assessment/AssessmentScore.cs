using System.ComponentModel.DataAnnotations;
using Entities.Common;

namespace Entities.Assessment;

public sealed class AssessmentScore : IEntity
{
    public int Id { get; set; }
    public int AssessmentSubmissionId { get; set; }
    public int? AssessmentSectionId { get; set; }

    [Required, StringLength(160)]
    public string SectionTitleSnapshot { get; set; } = string.Empty;

    public decimal ScoreAverage { get; set; }
    public decimal Percent { get; set; }
    public decimal SectionWeight { get; set; }
}
