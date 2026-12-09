namespace Services.Pricing;

public sealed class TircheTrussHeightOption(string code, string title, decimal factor)
{
    public string Code { get; } = code;
    public string Title { get; } = title;
    public decimal Factor { get; } = factor;
}

public static class TircheTrussHeightCatalog
{
    public static IReadOnlyList<TircheTrussHeightOption> Options { get; } =
    [
        new("TRUSS-HEIGHT-20", "۲۰ سانتی‌متر", 0.25m),
        new("TRUSS-HEIGHT-25", "۲۵ سانتی‌متر", 0.25m),
        new("TRUSS-HEIGHT-30", "۳۰ سانتی‌متر", 0.30m),
        new("TRUSS-HEIGHT-35", "۳۵ سانتی‌متر", 0.35m)
    ];

    public static TircheTrussHeightOption? Find(string? code) =>
        string.IsNullOrWhiteSpace(code)
            ? null
            : Options.SingleOrDefault(option => option.Code.Equals(code.Trim(), StringComparison.OrdinalIgnoreCase));
}
