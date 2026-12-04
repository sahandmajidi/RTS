using System.Security.Cryptography;
using Entities.Pricing;
using Services.Common;

namespace Services.Pricing;

public sealed class RtsPricingService(IDb db) : IRtsPricingService
{
    public IReadOnlyList<TircheProduct> GetEnabledProducts() => db.Query<TircheProduct>()
        .Where(item => item.IsEnabled)
        .OrderBy(item => item.Title)
        .ToList();

    public IReadOnlyList<TircheProduct> GetProductsForManagement() => db.Query<TircheProduct>()
        .OrderBy(item => item.Title)
        .ToList();

    public TircheProduct? GetProductForManagement(int id) => db.Query<TircheProduct>()
        .SingleOrDefault(item => item.Id == id);

    public IReadOnlyList<ProductRecipeComponent> GetRecipe(int productId) => db.Query<ProductRecipeComponent>()
        .Where(item => item.TircheProductId == productId)
        .OrderBy(item => item.SortOrder)
        .ThenBy(item => item.Id)
        .ToList();

    public IReadOnlyList<PricingRate> GetRateHistory(int take = 300) => db.Query<PricingRate>()
        .OrderByDescending(item => item.ValidFrom)
        .ThenByDescending(item => item.VersionNumber)
        .ThenByDescending(item => item.Id)
        .Take(Math.Clamp(take, 1, 1000))
        .ToList();

    public IReadOnlyList<PriceCalculation> GetRecentCalculations(int take = 100) => db.Query<PriceCalculation>()
        .OrderByDescending(item => item.CalculatedAtUtc)
        .Take(Math.Clamp(take, 1, 500))
        .ToList();

    public PriceCalculation? GetCalculation(string trackingCode)
    {
        var calculation = db.Query<PriceCalculation>()
            .SingleOrDefault(item => item.TrackingCode == trackingCode);
        if (calculation is not null)
        {
            calculation.Lines = db.Query<PriceCalculationLine>()
                .Where(item => item.PriceCalculationId == calculation.Id)
                .OrderBy(item => item.Id)
                .ToList();
        }

        return calculation;
    }

    public void SaveProduct(TircheProduct product, IReadOnlyCollection<ProductRecipeComponent> recipe)
    {
        var code = product.Code.Trim().ToUpperInvariant();
        if (db.Query<TircheProduct>().Any(item => item.Code == code && item.Id != product.Id))
            throw new InvalidOperationException("کد این محصول قبلاً ثبت شده است.");

        var stored = product.Id > 0
            ? db.Set<TircheProduct>().SingleOrDefault(item => item.Id == product.Id)
            : null;

        if (product.Id > 0 && stored is null)
            throw new InvalidOperationException("محصول موردنظر پیدا نشد.");
        if (stored is not null && !stored.Code.Equals(code, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("کد محصول پس از ثبت قابل تغییر نیست؛ برای کد تازه محصول جدید بسازید.");
        if (!product.SalesUnit.Trim().Equals("متر", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("محاسبه فعلی سفارش را بر اساس متر طول انجام می‌دهد؛ واحد فروش را «متر» وارد کنید.");

        if (recipe.Any(item => !Enum.IsDefined(item.Kind) || item.Kind == PricingComponentKind.PurchasePerMeter ||
                               !Enum.IsDefined(item.ConsumptionBasis)))
            throw new InvalidOperationException("قیمت خرید را در بخش نرخ‌ها ثبت کنید؛ این نوع برای اجزای recipe نیست.");

        if (recipe.Any(item => string.IsNullOrWhiteSpace(item.SpecificationCode) || string.IsNullOrWhiteSpace(item.Title) ||
                               string.IsNullOrWhiteSpace(item.Unit) || item.QuantityPerMeter <= 0 ||
                               item.WastePercent is < 0 or > 100))
            throw new InvalidOperationException("مقدار مصرف باید مثبت باشد و درصد پرت بین صفر تا ۱۰۰ قرار بگیرد.");

        var target = stored ?? db.Set<TircheProduct>().Add(new TircheProduct()).Entity;
        target.Code = code;
        target.Title = product.Title.Trim();
        target.Description = product.Description.Trim();
        target.SalesUnit = product.SalesUnit.Trim();
        target.IsEnabled = product.IsEnabled;
        target.UpdatedAtUtc = DateTime.UtcNow;
        if (stored is null)
            target.CreatedAtUtc = DateTime.UtcNow;

        db.Save();

        var oldRecipe = db.Set<ProductRecipeComponent>()
            .Where(item => item.TircheProductId == target.Id)
            .ToList();
        if (oldRecipe.Count > 0)
            db.Set<ProductRecipeComponent>().RemoveRange(oldRecipe);

        foreach (var component in recipe)
        {
            db.Set<ProductRecipeComponent>().Add(new ProductRecipeComponent
            {
                TircheProductId = target.Id,
                Kind = component.Kind,
                ConsumptionBasis = component.ConsumptionBasis,
                SpecificationCode = component.SpecificationCode.Trim().ToUpperInvariant(),
                Title = component.Title.Trim(),
                Unit = component.Unit.Trim(),
                QuantityPerMeter = component.QuantityPerMeter,
                WastePercent = component.WastePercent,
                SortOrder = component.SortOrder
            });
        }

        db.Save();
    }

    public void AddRate(PricingRate rate, string recordedBy)
    {
        if (!Enum.IsDefined(rate.Kind) || string.IsNullOrWhiteSpace(rate.SpecificationCode))
            throw new InvalidOperationException("نوع نرخ یا کد مشخصات معتبر نیست.");
        if (rate.Amount <= 0)
            throw new InvalidOperationException("مبلغ نرخ باید بزرگ‌تر از صفر باشد.");
        if (string.IsNullOrWhiteSpace(rate.Title) || string.IsNullOrWhiteSpace(rate.Unit) || string.IsNullOrWhiteSpace(rate.Currency))
            throw new InvalidOperationException("عنوان، واحد نرخ و واحد پول الزامی هستند.");
        if (rate.ValidUntil is DateOnly validUntil && validUntil < rate.ValidFrom)
            throw new InvalidOperationException("تاریخ پایان نمی‌تواند پیش از تاریخ شروع باشد.");

        rate.SpecificationCode = rate.SpecificationCode.Trim().ToUpperInvariant();
        rate.City = (rate.City ?? string.Empty).Trim().ToUpperInvariant();
        rate.Title = rate.Title.Trim();
        rate.Unit = rate.Unit.Trim();
        rate.Currency = rate.Currency.Trim();
        rate.Source = rate.Source.Trim();
        rate.Notes = rate.Notes.Trim();
        rate.RecordedBy = recordedBy.Trim();

        var versions = db.Set<PricingRate>().Where(item =>
                item.Kind == rate.Kind &&
                item.SpecificationCode == rate.SpecificationCode &&
                item.City == rate.City)
            .OrderBy(item => item.ValidFrom)
            .ThenBy(item => item.VersionNumber)
            .ToList();

        if (versions.Any(item => IntervalsOverlap(item.ValidFrom, item.ValidUntil, rate.ValidFrom, rate.ValidUntil) &&
                                 !item.Currency.Equals(rate.Currency, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("واحد پول نسخه‌های هم‌پوشان باید یکسان باشد.");

        foreach (var previous in versions)
        {
            if (!IntervalsOverlap(previous.ValidFrom, previous.ValidUntil, rate.ValidFrom, rate.ValidUntil))
                continue;

            if (previous.ValidFrom > rate.ValidFrom ||
                previous.ValidFrom == rate.ValidFrom && rate.ValidUntil < previous.ValidFrom)
            {
                throw new InvalidOperationException("تاریخ اعتبار این نرخ با نسخه‌ای که از آینده شروع می‌شود تداخل دارد.");
            }

            previous.ValidUntil = previous.ValidFrom == rate.ValidFrom
                ? rate.ValidFrom
                : rate.ValidFrom.AddDays(-1);
            db.Update(previous);
        }

        rate.VersionNumber = versions.Count == 0 ? 1 : versions.Max(item => item.VersionNumber) + 1;
        rate.CreatedAtUtc = DateTime.UtcNow;
        db.Set<PricingRate>().Add(rate);
        db.Save();
    }

    public PriceCalculationOutcome Calculate(PriceCalculationRequest request)
    {
        if (!Enum.IsDefined(request.Mode))
            return PriceCalculationOutcome.Failure("حالت محاسبه معتبر نیست.");
        if (request.LengthMeters <= 0 || request.Quantity <= 0)
            return PriceCalculationOutcome.Failure("طول و تعداد باید بیشتر از صفر باشند.");

        var product = db.Query<TircheProduct>().SingleOrDefault(item => item.Id == request.ProductId && item.IsEnabled);
        if (product is null)
            return PriceCalculationOutcome.Failure("این محصول برای محاسبه فعال نیست.");

        var city = request.City.Trim().ToUpperInvariant();
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var calculationLines = new List<PriceCalculationLine>();

        if (request.Mode == PriceCalculationMode.Purchase)
        {
            var rate = FindRate(PricingComponentKind.PurchasePerMeter, product.Code, city, today);
            if (rate is null)
                return PriceCalculationOutcome.Failure("نرخ خرید فعالی برای این محصول و شهر ثبت نشده است.");
            if (!rate.Unit.Equals(product.SalesUnit, StringComparison.OrdinalIgnoreCase))
                return PriceCalculationOutcome.Failure("واحد نرخ خرید با واحد فروش محصول یکسان نیست.");

            var totalLength = request.LengthMeters * request.Quantity;
            calculationLines.Add(new PriceCalculationLine
            {
                PricingRateId = rate.Id,
                Kind = rate.Kind,
                SpecificationCode = rate.SpecificationCode,
                TitleSnapshot = rate.Title,
                UnitSnapshot = rate.Unit,
                CurrencySnapshot = rate.Currency,
                Quantity = totalLength,
                RateAmount = rate.Amount,
                LineAmount = decimal.Round(totalLength * rate.Amount, 2, MidpointRounding.AwayFromZero)
            });
        }
        else
        {
            var recipe = GetRecipe(product.Id);
            if (recipe.Count == 0)
                return PriceCalculationOutcome.Failure("recipe تولید این محصول هنوز تعریف نشده است.");

            foreach (var component in recipe)
            {
                var rate = FindRate(component.Kind, component.SpecificationCode, city, today);
                if (rate is null)
                    return PriceCalculationOutcome.Failure($"نرخ فعال برای «{component.Title}» ثبت نشده است.");
                if (!rate.Unit.Equals(component.Unit, StringComparison.OrdinalIgnoreCase))
                    return PriceCalculationOutcome.Failure($"واحد نرخ «{component.Title}» با واحد مصرف recipe یکسان نیست.");

                if (!Enum.IsDefined(component.ConsumptionBasis))
                    return PriceCalculationOutcome.Failure($"مبنای مصرف «{component.Title}» معتبر نیست.");

                var productBasis = component.ConsumptionBasis == PricingConsumptionBasis.PerPiece
                    ? request.Quantity
                    : request.LengthMeters * request.Quantity;
                var baseQuantity = component.QuantityPerMeter * productBasis;
                var quantityWithWaste = baseQuantity * (1 + component.WastePercent / 100m);
                calculationLines.Add(new PriceCalculationLine
                {
                    PricingRateId = rate.Id,
                    Kind = component.Kind,
                    SpecificationCode = component.SpecificationCode,
                    TitleSnapshot = component.Title,
                    UnitSnapshot = component.Unit,
                    CurrencySnapshot = rate.Currency,
                    Quantity = decimal.Round(quantityWithWaste, 6, MidpointRounding.AwayFromZero),
                    RateAmount = rate.Amount,
                    LineAmount = decimal.Round(quantityWithWaste * rate.Amount, 2, MidpointRounding.AwayFromZero)
                });
            }

            if (calculationLines.Select(item => item.CurrencySnapshot).Distinct(StringComparer.OrdinalIgnoreCase).Count() > 1)
                return PriceCalculationOutcome.Failure("واحد پول نرخ‌های recipe یکسان نیست.");
        }

        var total = calculationLines.Sum(item => item.LineAmount);
        var totalLengthForOrder = request.LengthMeters * request.Quantity;
        var calculation = new PriceCalculation
        {
            TrackingCode = CreateTrackingCode(),
            Mode = request.Mode,
            TircheProductId = product.Id,
            ProductCodeSnapshot = product.Code,
            ProductTitleSnapshot = product.Title,
            CurrencySnapshot = calculationLines[0].CurrencySnapshot,
            LengthMeters = request.LengthMeters,
            Quantity = request.Quantity,
            City = request.City.Trim(),
            TotalAmount = total,
            AmountPerMeter = decimal.Round(total / totalLengthForOrder, 2, MidpointRounding.AwayFromZero),
            CalculatedAtUtc = DateTime.UtcNow,
            Lines = calculationLines
        };

        db.Set<PriceCalculation>().Add(calculation);
        db.Save();
        return PriceCalculationOutcome.Success(calculation);
    }

    private PricingRate? FindRate(PricingComponentKind kind, string specificationCode, string city, DateOnly today)
    {
        var code = specificationCode.Trim().ToUpperInvariant();
        var rates = db.Query<PricingRate>()
            .Where(item => item.Kind == kind && item.SpecificationCode == code && item.ValidFrom <= today &&
                           (item.ValidUntil == null || item.ValidUntil >= today) &&
                           (item.City == city || item.City == string.Empty))
            .ToList();

        return rates.OrderByDescending(item => item.City == city)
            .ThenByDescending(item => item.ValidFrom)
            .ThenByDescending(item => item.VersionNumber)
            .FirstOrDefault();
    }

    private static bool IntervalsOverlap(DateOnly firstStart, DateOnly? firstEnd, DateOnly secondStart, DateOnly? secondEnd) =>
        (firstEnd is null || firstEnd >= secondStart) &&
        (secondEnd is null || secondEnd >= firstStart);

    private static string CreateTrackingCode() => $"RTS-{Convert.ToHexString(RandomNumberGenerator.GetBytes(10))}";
}
