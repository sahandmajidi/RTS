using System.ComponentModel.DataAnnotations;
using Entities.Common;

namespace Entities.Pricing;

public sealed class TircheProduct : IEntity
{
    public int Id { get; set; }

    [Required, StringLength(40), RegularExpression("^[a-zA-Z0-9][a-zA-Z0-9._-]*$")]
    public string Code { get; set; } = string.Empty;

    [Required, StringLength(160)]
    public string Title { get; set; } = string.Empty;

    [StringLength(600)]
    public string Description { get; set; } = string.Empty;

    [Required, StringLength(30)]
    public string SalesUnit { get; set; } = "متر";

    public bool IsEnabled { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;

    public List<ProductRecipeComponent> RecipeComponents { get; set; } = [];
}
