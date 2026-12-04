using System.ComponentModel.DataAnnotations;
using Entities.Common;

namespace Entities.Assessment;

public sealed class AssessmentSubmission : IEntity
{
    public int Id { get; set; }

    [Required, StringLength(24)]
    public string TrackingCode { get; set; } = string.Empty;

    public int AssessmentTemplateId { get; set; }

    [Required, StringLength(160)]
    public string TemplateTitleSnapshot { get; set; } = string.Empty;

    [Required, StringLength(160)]
    public string ContactName { get; set; } = string.Empty;

    [Required, StringLength(30)]
    public string Phone { get; set; } = string.Empty;

    [Required, StringLength(160)]
    public string FactoryName { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string City { get; set; } = string.Empty;

    [StringLength(160)]
    public string BusinessType { get; set; } = string.Empty;

    public decimal? MonthlyCapacity { get; set; }
    public int? YearsOperating { get; set; }
    public decimal OverallScore { get; set; }
    public decimal OverallPercent { get; set; }

    [Required, StringLength(120)]
    public string ResultTitle { get; set; } = string.Empty;

    public DateTime SubmittedAtUtc { get; set; } = DateTime.UtcNow;
}
