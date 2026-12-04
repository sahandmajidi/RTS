using Entities.Assessment;

namespace Services.Assessment;

public interface IRtsAssessmentService
{
    AssessmentTemplate? GetPublishedTemplate();
    AssessmentQuestionnaire? GetPublishedQuestionnaire();
    AssessmentPublicResult? GetPublicResult(string trackingCode);
    AssessmentTemplate GetTemplateForManagement();
    IReadOnlyList<AssessmentSection> GetSectionsForManagement();
    AssessmentSection? GetSectionForManagement(int id);
    AssessmentQuestion? GetQuestionForManagement(int id);
    IReadOnlyList<AssessmentOption> GetQuestionOptionsForManagement(int questionId);
    IReadOnlyList<AssessmentQuestionManagementRow> GetQuestionsForManagement();
    IReadOnlyList<AssessmentSubmissionSummary> GetRecentSubmissions(int take = 200);
    Task<AssessmentSubmitOutcome> SubmitAsync(AssessmentSubmitRequest request);
    void SaveTemplate(AssessmentTemplate template);
    void SaveSection(AssessmentSection section);
    void SaveQuestion(AssessmentQuestion question, IReadOnlyCollection<AssessmentOption> options);
    void SetSectionEnabled(int id, bool enabled);
    void SetQuestionEnabled(int id, bool enabled);
    void UpdateLeadStatus(int leadId, LeadStatus status, string performedBy);
}

public sealed class AssessmentQuestionnaire
{
    public AssessmentTemplate Template { get; init; } = new();
    public IReadOnlyList<AssessmentQuestionnaireSection> Sections { get; init; } = [];
}

public sealed class AssessmentQuestionnaireSection
{
    public AssessmentSection Section { get; init; } = new();
    public IReadOnlyList<AssessmentQuestionnaireQuestion> Questions { get; init; } = [];
}

public sealed class AssessmentQuestionnaireQuestion
{
    public AssessmentQuestion Question { get; init; } = new();
    public IReadOnlyList<AssessmentOption> Options { get; init; } = [];
}

public sealed class AssessmentAnswerInput
{
    public int QuestionId { get; init; }
    public int? OptionId { get; init; }
}

public sealed class AssessmentSubmitRequest
{
    public string ContactName { get; init; } = string.Empty;
    public string Phone { get; init; } = string.Empty;
    public string FactoryName { get; init; } = string.Empty;
    public string City { get; init; } = string.Empty;
    public string BusinessType { get; init; } = string.Empty;
    public decimal? MonthlyCapacity { get; init; }
    public int? YearsOperating { get; init; }
    public IReadOnlyList<AssessmentAnswerInput> Answers { get; init; } = [];
}

public sealed class AssessmentSubmitOutcome
{
    private AssessmentSubmitOutcome(AssessmentPublicResult? result, string? error)
    {
        Result = result;
        Error = error;
    }

    public AssessmentPublicResult? Result { get; }
    public string? Error { get; }
    public bool Succeeded => Result is not null;

    public static AssessmentSubmitOutcome Success(AssessmentPublicResult result) => new(result, null);
    public static AssessmentSubmitOutcome Failure(string error) => new(null, error);
}

public sealed class AssessmentPublicResult
{
    public string TrackingCode { get; init; } = string.Empty;
    public string TemplateTitle { get; init; } = string.Empty;
    public string ResultTitle { get; init; } = string.Empty;
    public decimal OverallScore { get; init; }
    public decimal OverallPercent { get; init; }
    public DateTime SubmittedAtUtc { get; init; }
    public IReadOnlyList<AssessmentSectionResult> Sections { get; init; } = [];
}

public sealed class AssessmentSectionResult
{
    public string Title { get; init; } = string.Empty;
    public decimal ScoreAverage { get; init; }
    public decimal Percent { get; init; }
}

public sealed class AssessmentQuestionManagementRow
{
    public AssessmentQuestion Question { get; init; } = new();
    public AssessmentSection Section { get; init; } = new();
    public int OptionCount { get; init; }
}

public sealed class AssessmentSubmissionSummary
{
    public AssessmentSubmission Submission { get; init; } = new();
    public Lead? Lead { get; init; }
    public IReadOnlyList<AssessmentSectionResult> Sections { get; init; } = [];
    public IReadOnlyList<AssessmentAnswerSummary> Answers { get; init; } = [];
    public DateTime? NextActionDueUtc { get; init; }
    public bool HasOpenFollowUp { get; init; }
}

public sealed class AssessmentAnswerSummary
{
    public string SectionTitle { get; init; } = string.Empty;
    public string QuestionTitle { get; init; } = string.Empty;
    public string OptionTitle { get; init; } = string.Empty;
    public decimal Score { get; init; }
}
