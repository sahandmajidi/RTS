using Entities.Common;

namespace Entities.Common.Authorization;

public class MenuItem : IEntity
{
    public int Id { get; set; }
    public string ApplicationKey { get; set; } = string.Empty;
    public string Area { get; set; } = "public";
    public string Key { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Url { get; set; } = "/";
    public string? Icon { get; set; }
    public int? ParentId { get; set; }
    public int SortOrder { get; set; }
    public bool Enabled { get; set; } = true;
}
