using Entities.Common;

namespace Services.Common.Menu;

public interface IMenuService
{
    IReadOnlyList<MenuItemViewModel> GetMenu(string applicationKey, string area, Actor? actor = null);
}

public sealed class MenuItemViewModel
{
    public int Id { get; init; }
    public string Key { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public string Url { get; init; } = string.Empty;
    public string? Icon { get; init; }
    public int? ParentId { get; init; }
    public int SortOrder { get; init; }
    public List<MenuItemViewModel> Children { get; } = [];
}
