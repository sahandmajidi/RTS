using System.ComponentModel.DataAnnotations;
using Entities.Common;

namespace Entities.Assessment;

public sealed class AssessmentSection : IEntity
{
    public int Id { get; set; }
    public int AssessmentTemplateId { get; set; }

    [Required, StringLength(60)]
    public string Code { get; set; } = string.Empty;

    [Required, StringLength(160)]
    public string Title { get; set; } = string.Empty;

    [StringLength(600)]
    public string Description { get; set; } = string.Empty;

    public int SortOrder { get; set; }
    public decimal Weight { get; set; } = 1;
    public bool IsActive { get; set; } = true;
}
