using Entities.Pricing;

namespace Services.Pricing;

public interface IRtsPricingService
{
    IReadOnlyList<TircheProduct> GetEnabledProducts();
    IReadOnlyList<TircheProduct> GetProductsForManagement();
    TircheProduct? GetProductForManagement(int id);
    IReadOnlyList<ProductRecipeComponent> GetRecipe(int productId);
    IReadOnlyList<PricingRate> GetRateHistory(int take = 300);
    IReadOnlyList<PriceCalculation> GetRecentCalculations(int take = 100);
    PriceCalculation? GetCalculation(string trackingCode);
    void SaveProduct(TircheProduct product, IReadOnlyCollection<ProductRecipeComponent> recipe);
    void AddRate(PricingRate rate, string recordedBy);
    PriceCalculationOutcome Calculate(PriceCalculationRequest request);
}

public sealed class PriceCalculationRequest(
    PriceCalculationMode mode,
    int productId,
    decimal lengthMeters,
    int quantity,
    string city)
{
    public PriceCalculationMode Mode { get; } = mode;
    public int ProductId { get; } = productId;
    public decimal LengthMeters { get; } = lengthMeters;
    public int Quantity { get; } = quantity;
    public string City { get; } = city;
}

public sealed class PriceCalculationOutcome
{
    private PriceCalculationOutcome(PriceCalculation? calculation, string? error)
    {
        Calculation = calculation;
        Error = error;
    }

    public PriceCalculation? Calculation { get; }
    public string? Error { get; }
    public bool Succeeded => Calculation is not null;

    public static PriceCalculationOutcome Success(PriceCalculation calculation) => new PriceCalculationOutcome(calculation, null);
    public static PriceCalculationOutcome Failure(string error) => new PriceCalculationOutcome(null, error);
}
