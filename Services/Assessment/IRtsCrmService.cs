using Entities.Assessment;

namespace Services.Assessment;

public interface IRtsCrmService
{
    IReadOnlyList<CrmLeadRow> GetLeads(
        LeadStatus? status = null,
        LeadRequestType? requestType = null,
        string? search = null,
        int page = 1,
        int pageSize = 50);
    int CountLeads(LeadStatus? status = null, LeadRequestType? requestType = null, string? search = null);
    CrmLeadDetails? GetLeadDetails(int leadId);
    CrmPipelineReport GetPipelineReport();
    IReadOnlyList<CrmTaskRow> GetOpenTasks(int take = 20);
    Task<int> CreatePublicRequestAsync(PublicLeadRequest request);
    void UpdateStatus(int leadId, LeadStatus status, string performedBy);
    void AddInternalNote(int leadId, string note, string performedBy);
    void AddFollowUpTask(int leadId, string description, DateTime? dueAtUtc, string performedBy);
    void CompleteFollowUpTask(int activityId, string performedBy);
}

public sealed class PublicLeadRequest
{
    public LeadRequestType RequestType { get; init; }
    public string ContactName { get; init; } = string.Empty;
    public string Phone { get; init; } = string.Empty;
    public string Company { get; init; } = string.Empty;
    public string City { get; init; } = string.Empty;
    public string JobTitle { get; init; } = string.Empty;
    public string Message { get; init; } = string.Empty;
}

public sealed class CrmLeadRow
{
    public Lead Lead { get; init; } = new();
    public int OpenTaskCount { get; init; }
    public DateTime? NextTaskDueAtUtc { get; init; }
}

public sealed class CrmLeadDetails
{
    public Lead Lead { get; init; } = new();
    public IReadOnlyList<LeadActivity> Activities { get; init; } = [];
}

public sealed class CrmTaskRow
{
    public LeadActivity Activity { get; init; } = new();
    public Lead Lead { get; init; } = new();
}

public sealed class CrmPipelineReport
{
    public int Total { get; init; }
    public int New { get; init; }
    public int InProgress { get; init; }
    public int Contacted { get; init; }
    public int Converted { get; init; }
    public int Closed { get; init; }
    public int OpenTaskCount { get; init; }
    public decimal ConversionPercent => Total == 0 ? 0 : Math.Round(Converted * 100m / Total, 1);
}
