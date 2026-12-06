using System.ComponentModel.DataAnnotations;
using Entities.Assessment;
using Microsoft.AspNetCore.Mvc;
using RTS.Pages.App;
using Services.Assessment;

namespace RTS.Pages.App.CRM;

public sealed class IndexModel(IRtsCrmService crmService) : RtsPermissionPageModel
{
    private const int PageSize = 50;

    protected override string RequiredPermission => "rts.leads.manage";

    [BindProperty(SupportsGet = true)]
    public LeadStatus? StatusFilter { get; set; }

    [BindProperty(SupportsGet = true)]
    public LeadRequestType? RequestTypeFilter { get; set; }

    [BindProperty(SupportsGet = true)]
    public string Search { get; set; } = string.Empty;

    [BindProperty(SupportsGet = true)]
    public int PageNumber { get; set; } = 1;

    public IReadOnlyList<CrmLeadRow> Leads { get; private set; } = [];
    public IReadOnlyList<CrmTaskRow> OpenTasks { get; private set; } = [];
    public CrmPipelineReport Report { get; private set; } = new();
    public int TotalLeadCount { get; private set; }
    public int PageCount => Math.Max(1, (int)Math.Ceiling(TotalLeadCount / (double)PageSize));

    public void OnGet()
    {
        if (StatusFilter is not null && !Enum.IsDefined(StatusFilter.Value))
            StatusFilter = null;
        if (RequestTypeFilter is not null && !Enum.IsDefined(RequestTypeFilter.Value))
            RequestTypeFilter = null;
        Search = Search?.Trim() ?? string.Empty;
        if (Search.Length > 100)
            Search = Search[..100];
        TotalLeadCount = crmService.CountLeads(StatusFilter, RequestTypeFilter, Search);
        PageNumber = Math.Clamp(PageNumber, 1, PageCount);
        Leads = crmService.GetLeads(StatusFilter, RequestTypeFilter, Search, PageNumber, PageSize);
        OpenTasks = crmService.GetOpenTasks(20);
        Report = crmService.GetPipelineReport();
    }

    public static string DisplayName<TEnum>(TEnum value) where TEnum : struct, Enum =>
        typeof(TEnum).GetMember(value.ToString()).FirstOrDefault()?
            .GetCustomAttributes(typeof(DisplayAttribute), false).OfType<DisplayAttribute>().FirstOrDefault()?.GetName()
        ?? value.ToString();

    public static string LocalDate(DateTime? utc) => utc is null ? "زمان‌بندی نشده" :
        Infrastructure.RtsIranTime.ToTehran(utc.Value).ToString("yyyy/MM/dd HH:mm");

    public static bool IsOverdue(DateTime? utc) => utc is not null && utc.Value < DateTime.UtcNow;
}
