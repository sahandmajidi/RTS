using Entities.Common;

namespace Entities.Common.Authorization;

public class Role : IEntity
{
    public int Id { get; set; }
    public string ApplicationKey { get; set; } = string.Empty;
    public string Key { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int? LegacyUserType { get; set; }
    public bool Enabled { get; set; } = true;
}
