using Entities.Pricing;

namespace Services.Pricing;

public interface IRtsPricingService
{
    IReadOnlyList<TircheProduct> GetEnabledProducts();
    IReadOnlyList<TircheProduct> GetProductsForManagement();
    TircheProduct? GetProductForManagement(int id);
    IReadOnlyList<ProductRecipeComponent> GetRecipe(int productId);
    IReadOnlyList<PricingRate> GetRateHistory(int take = 300);
    IReadOnlyList<PricingRate> GetRateOptions(PricingComponentKind kind, string city = "");
    IReadOnlyList<PricingRate> GetRateSpecifications();
    IReadOnlyList<PricingRate> GetLatestRateSet();
    IReadOnlyList<TircheZigzagSpecification> GetZigzagSpecifications(bool enabledOnly = false);
    TircheZigzagSpecification? GetZigzagSpecification(string code);
    IReadOnlyList<PriceCalculation> GetRecentCalculations(int take = 100);
    PriceCalculation? GetCalculation(string trackingCode);
    void SaveProduct(TircheProduct product, IReadOnlyCollection<ProductRecipeComponent> recipe);
    void SaveZigzagSpecifications(IReadOnlyCollection<TircheZigzagSpecification> specifications);
    void AddRate(PricingRate rate, string recordedBy);
    Task<int> ImportRatesAsync(IReadOnlyCollection<PricingRate> rates, string recordedBy);
    PriceCalculationOutcome Calculate(PriceCalculationRequest request);
}

public sealed class PriceCalculationRequest(
    PriceCalculationMode mode,
    int productId,
    decimal lengthMeters,
    int quantity,
    string city,
    string bottomRebarCode = "",
    string topRebarCode = "",
    string zigzagCode = "",
    string heelCode = "",
    string reinforcement1Code = "",
    int reinforcement1Percent = 0,
    string reinforcement2Code = "",
    int reinforcement2Percent = 0,
    decimal trussHeightFactor = 0)
{
    public PriceCalculationMode Mode { get; } = mode;
    public int ProductId { get; } = productId;
    public decimal LengthMeters { get; } = lengthMeters;
    public int Quantity { get; } = quantity;
    public string City { get; } = city;
    public string BottomRebarCode { get; } = bottomRebarCode;
    public string TopRebarCode { get; } = topRebarCode;
    public string ZigzagCode { get; } = zigzagCode;
    public string HeelCode { get; } = heelCode;
    public string Reinforcement1Code { get; } = reinforcement1Code;
    public int Reinforcement1Percent { get; } = reinforcement1Percent;
    public string Reinforcement2Code { get; } = reinforcement2Code;
    public int Reinforcement2Percent { get; } = reinforcement2Percent;
    public decimal TrussHeightFactor { get; } = trussHeightFactor;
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
