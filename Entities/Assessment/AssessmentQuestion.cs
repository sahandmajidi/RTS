using System.ComponentModel.DataAnnotations;
using Entities.Common;

namespace Entities.Assessment;

public sealed class AssessmentQuestion : IEntity
{
    public int Id { get; set; }
    public int AssessmentSectionId { get; set; }

    [Required, StringLength(600)]
    public string Title { get; set; } = string.Empty;

    [StringLength(1200)]
    public string Prompt { get; set; } = string.Empty;

    public int SortOrder { get; set; }
    public decimal Weight { get; set; } = 1;
    public bool IsRequired { get; set; } = true;
    public bool IsActive { get; set; } = true;
}
