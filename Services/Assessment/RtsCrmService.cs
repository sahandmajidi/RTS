using Entities.Assessment;
using Microsoft.Extensions.Logging;
using Services.Common;

namespace Services.Assessment;

public sealed class RtsCrmService(IDb db, ILogger<RtsCrmService> logger) : IRtsCrmService
{
    public IReadOnlyList<CrmLeadRow> GetLeads(
        LeadStatus? status = null,
        LeadRequestType? requestType = null,
        string? search = null,
        int page = 1,
        int pageSize = 50)
    {
        var safePageSize = Math.Clamp(pageSize, 1, 100);
        var safePage = Math.Clamp(page, 1, int.MaxValue / safePageSize);
        var query = BuildLeadsQuery(status, requestType, search);
        var leads = query
            .OrderByDescending(lead => lead.CreatedAtUtc)
            .ThenByDescending(lead => lead.Id)
            .Skip((safePage - 1) * safePageSize)
            .Take(safePageSize)
            .ToList();
        var leadIds = leads.Select(lead => lead.Id).ToArray();
        var tasks = db.Query<LeadActivity>()
            .Where(activity => leadIds.Contains(activity.LeadId) && activity.Type == LeadActivityType.FollowUpTask && !activity.IsCompleted)
            .OrderBy(activity => activity.DueAtUtc ?? DateTime.MaxValue)
            .ToList()
            .GroupBy(activity => activity.LeadId)
            .ToDictionary(group => group.Key, group => group.ToList());

        return leads.Select(lead =>
        {
            var openTasks = tasks.GetValueOrDefault(lead.Id, []);
            return new CrmLeadRow
            {
                Lead = lead,
                OpenTaskCount = openTasks.Count,
                NextTaskDueAtUtc = openTasks.FirstOrDefault()?.DueAtUtc
            };
        }).ToList();
    }

    public int CountLeads(LeadStatus? status = null, LeadRequestType? requestType = null, string? search = null) =>
        BuildLeadsQuery(status, requestType, search).Count();

    private IQueryable<Lead> BuildLeadsQuery(LeadStatus? status, LeadRequestType? requestType, string? search)
    {
        var query = db.Query<Lead>();
        if (status is not null)
            query = query.Where(lead => lead.Status == status.Value);
        if (requestType is not null)
            query = query.Where(lead => lead.RequestType == requestType.Value);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            if (term.Length > 100)
                term = term[..100];
            query = query.Where(lead => lead.ContactName.Contains(term) || lead.Phone.Contains(term) ||
                                        lead.Company.Contains(term) || lead.City.Contains(term));
        }
        return query;
    }

    public CrmLeadDetails? GetLeadDetails(int leadId)
    {
        var lead = db.Query<Lead>().SingleOrDefault(item => item.Id == leadId);
        if (lead is null)
            return null;

        return new CrmLeadDetails
        {
            Lead = lead,
            Activities = db.Query<LeadActivity>()
                .Where(activity => activity.LeadId == leadId)
                .OrderByDescending(activity => activity.CreatedAtUtc)
                .ToList()
        };
    }

    public CrmPipelineReport GetPipelineReport()
    {
        var counts = db.Query<Lead>().GroupBy(lead => lead.Status)
            .Select(group => new { Status = group.Key, Count = group.Count() })
            .ToList()
            .ToDictionary(item => item.Status, item => item.Count);
        var total = counts.Values.Sum();
        return new CrmPipelineReport
        {
            Total = total,
            New = counts.GetValueOrDefault(LeadStatus.New),
            InProgress = counts.GetValueOrDefault(LeadStatus.InProgress),
            Contacted = counts.GetValueOrDefault(LeadStatus.Contacted),
            Converted = counts.GetValueOrDefault(LeadStatus.Converted),
            Closed = counts.GetValueOrDefault(LeadStatus.Closed),
            OpenTaskCount = db.Query<LeadActivity>().Count(activity => activity.Type == LeadActivityType.FollowUpTask && !activity.IsCompleted)
        };
    }

    public IReadOnlyList<CrmTaskRow> GetOpenTasks(int take = 20)
    {
        var activities = db.Query<LeadActivity>()
            .Where(activity => activity.Type == LeadActivityType.FollowUpTask && !activity.IsCompleted)
            .OrderBy(activity => activity.DueAtUtc ?? DateTime.MaxValue)
            .ThenBy(activity => activity.CreatedAtUtc)
            .Take(Math.Clamp(take, 1, 100))
            .ToList();
        var leadIds = activities.Select(activity => activity.LeadId).Distinct().ToArray();
        var leads = db.Query<Lead>().Where(lead => leadIds.Contains(lead.Id)).ToDictionary(lead => lead.Id);
        return activities.Where(activity => leads.ContainsKey(activity.LeadId))
            .Select(activity => new CrmTaskRow { Activity = activity, Lead = leads[activity.LeadId] })
            .ToList();
    }

    public async Task<int> CreatePublicRequestAsync(PublicLeadRequest request)
    {
        if (!IsPublicRequestType(request.RequestType))
            throw new InvalidOperationException("نوع درخواست معتبر نیست.");

        var now = DateTime.UtcNow;
        var lead = new Lead
        {
            RequestType = request.RequestType,
            ContactName = Required(request.ContactName, 160, "نام و نام خانوادگی"),
            Phone = Required(request.Phone, 30, "شماره همراه"),
            Company = Optional(request.Company, 160),
            City = Optional(request.City, 100),
            JobTitle = Optional(request.JobTitle, 120),
            Message = Optional(request.Message, 2000),
            Source = "public-contact",
            Status = LeadStatus.New,
            CreatedAtUtc = now
        };

        await using var transaction = await db.BeginTransactionAsync();
        db.Add(lead);
        await db.SaveAsync();
        db.Add(new LeadActivity
        {
            LeadId = lead.Id,
            Type = LeadActivityType.PublicRequestReceived,
            Description = $"درخواست «{RequestTypeTitle(request.RequestType)}» از فرم تماس دریافت شد.",
            CreatedAtUtc = now
        });
        db.Add(new LeadActivity
        {
            LeadId = lead.Id,
            Type = LeadActivityType.FollowUpTask,
            Description = "بررسی درخواست و تماس با متقاضی.",
            CreatedAtUtc = now,
            DueAtUtc = now.AddDays(1)
        });
        await db.SaveAsync();
        await transaction.CommitAsync();
        logger.LogInformation("Public lead {LeadId} received with request type {RequestType}.", lead.Id, lead.RequestType);
        return lead.Id;
    }

    public void UpdateStatus(int leadId, LeadStatus status, string performedBy)
    {
        if (!Enum.IsDefined(status))
            throw new InvalidOperationException("وضعیت انتخاب‌شده معتبر نیست.");
        var lead = FindLead(leadId);
        if (lead.Status == status)
            return;

        var previous = lead.Status;
        lead.Status = status;
        AddActivity(leadId, LeadActivityType.StatusChanged, $"وضعیت از «{StatusTitle(previous)}» به «{StatusTitle(status)}» تغییر کرد.", performedBy);
        db.Save();
        logger.LogInformation("Lead {LeadId} status changed from {PreviousStatus} to {Status}.", leadId, previous, status);
    }

    public void AddInternalNote(int leadId, string note, string performedBy)
    {
        FindLead(leadId);
        var value = Required(note, 1000, "یادداشت");
        AddActivity(leadId, LeadActivityType.InternalNote, value, performedBy);
        db.Save();
        logger.LogInformation("Internal note added to lead {LeadId}.", leadId);
    }

    public void AddFollowUpTask(int leadId, string description, DateTime? dueAtUtc, string performedBy)
    {
        FindLead(leadId);
        var value = Required(description, 1000, "شرح وظیفه");
        db.Add(new LeadActivity
        {
            LeadId = leadId,
            Type = LeadActivityType.FollowUpTask,
            Description = value,
            PerformedBy = NormalizeActor(performedBy),
            CreatedAtUtc = DateTime.UtcNow,
            DueAtUtc = dueAtUtc
        });
        db.Save();
        logger.LogInformation("Follow-up task added to lead {LeadId}.", leadId);
    }

    public void CompleteFollowUpTask(int activityId, string performedBy)
    {
        var activity = db.Query<LeadActivity>().SingleOrDefault(item => item.Id == activityId && item.Type == LeadActivityType.FollowUpTask)
                       ?? throw new InvalidOperationException("وظیفه پیگیری پیدا نشد.");
        if (activity.IsCompleted)
            return;

        activity.IsCompleted = true;
        activity.PerformedBy = NormalizeActor(performedBy);
        db.Save();
        logger.LogInformation("Follow-up task {ActivityId} completed for lead {LeadId}.", activityId, activity.LeadId);
    }

    private Lead FindLead(int leadId) => db.Query<Lead>().SingleOrDefault(item => item.Id == leadId)
                                         ?? throw new InvalidOperationException("سرنخ پیدا نشد.");

    private void AddActivity(int leadId, LeadActivityType type, string description, string performedBy) => db.Add(new LeadActivity
    {
        LeadId = leadId,
        Type = type,
        Description = description,
        PerformedBy = NormalizeActor(performedBy),
        CreatedAtUtc = DateTime.UtcNow
    });

    private static bool IsPublicRequestType(LeadRequestType type) => type is LeadRequestType.FreeConsultation or
        LeadRequestType.MentoringSession or LeadRequestType.OnsiteFactoryAssessment;

    private static string Required(string? value, int maxLength, string fieldName)
    {
        var result = value?.Trim();
        if (string.IsNullOrWhiteSpace(result) || result.Length > maxLength)
            throw new InvalidOperationException($"{fieldName} الزامی است و حداکثر {maxLength} نویسه دارد.");
        return result;
    }

    private static string Optional(string? value, int maxLength) => (value ?? string.Empty).Trim() is { Length: > 0 } result
        ? result[..Math.Min(result.Length, maxLength)]
        : string.Empty;

    private static string NormalizeActor(string? value) => string.IsNullOrWhiteSpace(value) ? "پنل مدیریت" : value.Trim();

    private static string RequestTypeTitle(LeadRequestType type) => type switch
    {
        LeadRequestType.FreeConsultation => "مشاوره اولیه رایگان",
        LeadRequestType.MentoringSession => "جلسه منتورینگ",
        LeadRequestType.OnsiteFactoryAssessment => "ارزیابی حضوری کارخانه",
        _ => "ارزیابی اولیه کارخانه"
    };

    private static string StatusTitle(LeadStatus status) => status switch
    {
        LeadStatus.New => "جدید",
        LeadStatus.InProgress => "در حال پیگیری",
        LeadStatus.Contacted => "تماس انجام شد",
        LeadStatus.Closed => "بسته‌شده",
        LeadStatus.Converted => "تبدیل‌شده به همکاری",
        _ => status.ToString()
    };
}
