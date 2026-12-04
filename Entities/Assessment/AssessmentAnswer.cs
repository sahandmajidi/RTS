using System.ComponentModel.DataAnnotations;
using Entities.Common;

namespace Entities.Assessment;

public sealed class AssessmentAnswer : IEntity
{
    public int Id { get; set; }
    public int AssessmentSubmissionId { get; set; }
    public int? AssessmentQuestionId { get; set; }
    public int? AssessmentOptionId { get; set; }

    [Required, StringLength(600)]
    public string QuestionTitleSnapshot { get; set; } = string.Empty;

    [Required, StringLength(160)]
    public string SectionTitleSnapshot { get; set; } = string.Empty;

    [Required, StringLength(160)]
    public string OptionTitleSnapshot { get; set; } = string.Empty;

    public decimal Score { get; set; }
    public decimal QuestionWeight { get; set; }
}
