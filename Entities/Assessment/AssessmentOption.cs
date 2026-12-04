using System.ComponentModel.DataAnnotations;
using Entities.Common;

namespace Entities.Assessment;

public sealed class AssessmentOption : IEntity
{
    public int Id { get; set; }
    public int AssessmentQuestionId { get; set; }

    [Required, StringLength(160)]
    public string Title { get; set; } = string.Empty;

    public int Score { get; set; }
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
}
