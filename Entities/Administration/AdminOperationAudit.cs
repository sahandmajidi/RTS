using Entities.Common;

namespace Entities.Administration;

public sealed class AdminOperationAudit : IEntity
{
    public int Id { get; set; }
    public int? ActorUserId { get; set; }
    public string ActorName { get; set; } = string.Empty;
    public string PagePath { get; set; } = string.Empty;
    public string HandlerName { get; set; } = string.Empty;
    public string HttpMethod { get; set; } = string.Empty;
    public string Outcome { get; set; } = string.Empty;
    public string? TargetReference { get; set; }
    public string IpAddress { get; set; } = string.Empty;
    public DateTime OccurredAtUtc { get; set; }
}
