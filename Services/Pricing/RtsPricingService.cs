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

    public IReadOnlyList<TircheZigzagSpecification> GetZigzagSpecifications(bool enabledOnly = false)
    {
        var specifications = db.Query<TircheZigzagSpecification>();
        if (enabledOnly)
            specifications = specifications.Where(item => item.IsEnabled);

        return specifications.OrderBy(item => item.Title).ToList();
    }

    public TircheZigzagSpecification? GetZigzagSpecification(string code)
    {
        var normalizedCode = (code ?? string.Empty).Trim().ToUpperInvariant();
        return db.Query<TircheZigzagSpecification>()
            .SingleOrDefault(item => item.Code == normalizedCode && item.IsEnabled);
    }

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

    public IReadOnlyList<PricingRate> GetRateOptions(PricingComponentKind kind, string city = "")
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var normalizedCity = (city ?? string.Empty).Trim().ToUpperInvariant();
        var rates = db.Query<PricingRate>()
            .Where(item => item.Kind == kind && item.ValidFrom <= today &&
                           (item.ValidUntil == null || item.ValidUntil >= today) &&
                           (normalizedCity.Length > 0 ? item.City == normalizedCity || item.City == string.Empty : item.City == string.Empty))
            .ToList();

        return rates.GroupBy(item => item.SpecificationCode)
            .Select(group => group
                .OrderByDescending(item => normalizedCity.Length > 0 && item.City == normalizedCity)
                .ThenByDescending(item => item.City.Length == 0)
                .ThenByDescending(item => item.ValidFrom)
                .ThenByDescending(item => item.VersionNumber)
                .First())
            .OrderBy(item => item.Title)
            .ToList();
    }

    public IReadOnlyList<PricingRate> GetRateSpecifications() => GetLatestRateSet()
        .GroupBy(item => new { item.Kind, item.SpecificationCode })
        .Select(group => group.OrderByDescending(item => item.ValidFrom)
            .ThenByDescending(item => item.VersionNumber).ThenByDescending(item => item.Id).First())
        .OrderBy(item => item.Kind)
        .ThenBy(item => item.Title)
        .ToList();

    public IReadOnlyList<PricingRate> GetLatestRateSet() => db.Query<PricingRate>().ToList()
        .GroupBy(item => new { item.Kind, item.SpecificationCode, item.City })
        .Select(group => group.OrderByDescending(item => item.ValidFrom)
            .ThenByDescending(item => item.VersionNumber)
            .ThenByDescending(item => item.Id)
            .First())
        .OrderBy(item => item.Kind)
        .ThenBy(item => item.City)
        .ThenBy(item => item.Title)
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
                               item.QuantityPerMeter <= 0 ||
                               item.WastePercent is < 0 or > 100))
            throw new InvalidOperationException("مقدار مصرف باید مثبت باشد و درصد پرت بین صفر تا ۱۰۰ قرار بگیرد.");

        var specifications = db.Query<PricingRate>().ToList()
            .GroupBy(item => new { item.Kind, item.SpecificationCode })
            .Select(group => group.OrderByDescending(item => item.ValidFrom)
                .ThenByDescending(item => item.VersionNumber)
                .ThenByDescending(item => item.Id)
                .First())
            .ToList();
        foreach (var component in recipe)
        {
            var specification = specifications.FirstOrDefault(item => item.Kind == component.Kind &&
                item.SpecificationCode == component.SpecificationCode.Trim().ToUpperInvariant());
            if (specification is null)
                throw new InvalidOperationException($"مشخصهٔ «{component.SpecificationCode}» در فهرست مرکزی نرخ‌ها ثبت نشده است.");
            if (!string.IsNullOrWhiteSpace(component.Unit) &&
                !component.Unit.Equals(specification.Unit, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException($"واحد جزء «{component.Title}» با واحد مشخصهٔ مرکزی یکسان نیست.");
            component.Unit = specification.Unit;
        }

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

    public void SaveZigzagSpecifications(IReadOnlyCollection<TircheZigzagSpecification> specifications)
    {
        if (specifications.Count > 50)
            throw new InvalidOperationException("در هر بار حداکثر ۵۰ نوع زیگزاگ ذخیره می‌شود.");

        var specifiedCodes = specifications
            .Where(item => !string.IsNullOrWhiteSpace(item.Code))
            .Select(item => item.Code.Trim().ToUpperInvariant())
            .ToArray();
        if (specifiedCodes.Distinct(StringComparer.OrdinalIgnoreCase).Count() != specifiedCodes.Length)
            throw new InvalidOperationException("کد هر نوع زیگزاگ باید یکتا باشد.");

        var storedSpecifications = db.Set<TircheZigzagSpecification>().ToList();
        foreach (var specification in specifications.Where(item => !string.IsNullOrWhiteSpace(item.Code)))
        {
            var code = specification.Code.Trim().ToUpperInvariant();
            var title = (specification.Title ?? string.Empty).Trim();
            if (title.Length == 0)
                throw new InvalidOperationException($"عنوان نوع زیگزاگ «{code}» الزامی است.");
            if (specification.KilogramsPerTirche is <= 0)
                throw new InvalidOperationException($"وزن مصرفی «{title}» باید خالی یا بزرگ‌تر از صفر باشد.");

            var stored = specification.Id > 0
                ? storedSpecifications.SingleOrDefault(item => item.Id == specification.Id)
                : storedSpecifications.SingleOrDefault(item => item.Code == code);
            if (specification.Id > 0 && stored is null)
                throw new InvalidOperationException("نوع زیگزاگ برای ویرایش پیدا نشد.");
            if (stored is not null && !stored.Code.Equals(code, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("کد نوع زیگزاگ پس از ثبت قابل تغییر نیست.");
            if (stored is null)
            {
                stored = db.Set<TircheZigzagSpecification>().Add(new TircheZigzagSpecification()).Entity;
                stored.Code = code;
            }

            stored.Title = title;
            stored.KilogramsPerTirche = specification.KilogramsPerTirche;
            stored.IsEnabled = specification.IsEnabled;
            stored.UpdatedAtUtc = DateTime.UtcNow;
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

        var isTircheCalculatorRate = rate.Kind is PricingComponentKind.TircheRebarOption or
            PricingComponentKind.ZigzagWirePerKilogram or PricingComponentKind.TircheHeelOption;
        if (isTircheCalculatorRate && !rate.Currency.Trim().Equals("تومان", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("واحد پول نرخ‌های برآورد تیرچه باید تومان باشد.");
        if (isTircheCalculatorRate && !string.IsNullOrWhiteSpace(rate.City))
            throw new InvalidOperationException("نرخ‌های برآورد تیرچه به‌صورت سراسری ثبت می‌شوند؛ شهر را خالی بگذارید.");

        var expectedUnit = rate.Kind switch
        {
            PricingComponentKind.TircheHeelOption => "تومان/متر",
            PricingComponentKind.ZigzagWirePerKilogram => "تومان/کیلوگرم",
            _ => null
        };
        if (expectedUnit is not null && !rate.Unit.Trim().Equals(expectedUnit, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException($"واحد این نرخ باید «{expectedUnit}» باشد.");
        if (rate.Kind == PricingComponentKind.TircheRebarOption &&
            (!rate.Unit.Trim().Equals("تومان/کیلوگرم", StringComparison.OrdinalIgnoreCase) || rate.KilogramsPerMeter is not > 0))
            throw new InvalidOperationException("برای میلگرد قیمت هر کیلوگرم و وزن مثبت هر متر الزامی است.");
        if (rate.Kind == PricingComponentKind.ZigzagWirePerKilogram && rate.SpecificationCode != "ZIGZAG-WIRE" && rate.KilogramsPerMeter is not > 0)
            throw new InvalidOperationException("وزن مصرفی زیگزاگ در هر متر تیرچه باید بیشتر از صفر باشد.");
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

        var specificationRates = db.Query<PricingRate>()
            .Where(item => item.Kind == rate.Kind && item.SpecificationCode == rate.SpecificationCode)
            .ToList();
        if (rate.Kind is not (PricingComponentKind.ZigzagWirePerKilogram or PricingComponentKind.TircheRebarOption) &&
            specificationRates.Any(item => !item.Unit.Equals(rate.Unit, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("واحد یک مشخصه باید در همه شهرها و نسخه‌های نرخ ثابت بماند.");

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

    public async Task<int> ImportRatesAsync(IReadOnlyCollection<PricingRate> rates, string recordedBy)
    {
        if (rates.Count is 0 or > 500)
            throw new InvalidOperationException("مجموعهٔ نرخ‌ها باید بین ۱ تا ۵۰۰ مورد داشته باشد.");

        var duplicate = rates
            .GroupBy(item => $"{item.Kind}|{item.SpecificationCode.Trim().ToUpperInvariant()}|{item.City.Trim().ToUpperInvariant()}")
            .FirstOrDefault(group => group.Count() > 1);
        if (duplicate is not null)
            throw new InvalidOperationException("برای هر کد مشخصات و شهر فقط یک نرخ ثبت کنید.");

        await using var transaction = await db.BeginTransactionAsync();
        var rowNumber = 1;
        var importedCount = 0;
        try
        {
            foreach (var rate in rates)
            {
                rowNumber++;
                if (string.IsNullOrWhiteSpace(rate.SpecificationCode))
                    throw new InvalidOperationException($"ردیف {rowNumber}: کد مشخصات الزامی است.");

                var code = rate.SpecificationCode.Trim().ToUpperInvariant();
                var city = (rate.City ?? string.Empty).Trim().ToUpperInvariant();
                var previous = db.Query<PricingRate>()
                    .Where(item => item.Kind == rate.Kind && item.SpecificationCode == code && item.City == city)
                    .OrderByDescending(item => item.ValidFrom)
                    .ThenByDescending(item => item.VersionNumber)
                    .ThenByDescending(item => item.Id)
                    .FirstOrDefault();

                if (previous is not null)
                {
                    if (string.IsNullOrWhiteSpace(rate.Title)) rate.Title = previous.Title;
                    if (string.IsNullOrWhiteSpace(rate.Unit)) rate.Unit = previous.Unit;
                    if (string.IsNullOrWhiteSpace(rate.Currency)) rate.Currency = previous.Currency;
                    if (string.IsNullOrWhiteSpace(rate.Source)) rate.Source = previous.Source;
                    if (string.IsNullOrWhiteSpace(rate.Notes)) rate.Notes = previous.Notes;
                    if (previous.ValidUntil is null && previous.ValidFrom <= rate.ValidFrom &&
                        previous.Amount == rate.Amount && previous.KilogramsPerMeter == rate.KilogramsPerMeter && previous.Unit.Equals(rate.Unit, StringComparison.OrdinalIgnoreCase) &&
                        previous.Currency.Equals(rate.Currency, StringComparison.OrdinalIgnoreCase))
                        continue;
                }
                else if (string.IsNullOrWhiteSpace(rate.Title) || string.IsNullOrWhiteSpace(rate.Unit))
                {
                    throw new InvalidOperationException($"ردیف {rowNumber}: برای کد تازه، عنوان و واحد را هم وارد کنید.");
                }

                AddRate(rate, recordedBy);
                importedCount++;
            }

            await transaction.CommitAsync();
            return importedCount;
        }
        catch (InvalidOperationException exception)
        {
            await transaction.RollbackAsync();
            throw new InvalidOperationException(exception.Message.StartsWith("ردیف ", StringComparison.Ordinal)
                ? exception.Message
                : $"ردیف {rowNumber}: {exception.Message}", exception);
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public PriceCalculationOutcome Calculate(PriceCalculationRequest request)
    {
        if (!Enum.IsDefined(request.Mode))
            return PriceCalculationOutcome.Failure("حالت محاسبه معتبر نیست.");
        if (request.LengthMeters <= 0 || request.Quantity <= 0)
            return PriceCalculationOutcome.Failure("طول و تعداد باید بیشتر از صفر باشند.");

        var product = request.ProductId > 0
            ? db.Query<TircheProduct>().SingleOrDefault(item => item.Id == request.ProductId && item.IsEnabled)
            : db.Query<TircheProduct>().Where(item => item.IsEnabled).OrderBy(item => item.Id).FirstOrDefault();
        if (product is null)
            return PriceCalculationOutcome.Failure("این محصول برای محاسبه فعال نیست.");

        var city = (request.City ?? string.Empty).Trim().ToUpperInvariant();
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var calculationLines = new List<PriceCalculationLine>();

        if (request.Mode == PriceCalculationMode.TircheFormula)
            return CalculateTircheFormula(request, product, city, today);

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
            City = (request.City ?? string.Empty).Trim(),
            TotalAmount = total,
            AmountPerMeter = decimal.Round(total / totalLengthForOrder, 2, MidpointRounding.AwayFromZero),
            CalculatedAtUtc = DateTime.UtcNow,
            Lines = calculationLines
        };

        db.Set<PriceCalculation>().Add(calculation);
        db.Save();
        return PriceCalculationOutcome.Success(calculation);
    }

    private PriceCalculationOutcome CalculateTircheFormula(
        PriceCalculationRequest request,
        TircheProduct product,
        string city,
        DateOnly today)
    {
        if (request.LengthMeters is < 1 or > 12 || request.Quantity is < 1 or > 500)
            return PriceCalculationOutcome.Failure("طول باید بین ۱ تا ۱۲ متر و تعداد بین ۱ تا ۵۰۰ شاخه باشد.");

        var trussHeight = TircheTrussHeightCatalog.Find(request.TrussHeightCode);
        if (trussHeight is null)
            return PriceCalculationOutcome.Failure("ارتفاع خرپا معتبر نیست.");

        if (!IsValidReinforcement(request.Reinforcement1Code, request.Reinforcement1Percent) ||
            !IsValidReinforcement(request.Reinforcement2Code, request.Reinforcement2Percent))
            return PriceCalculationOutcome.Failure("در صورت انتخاب تقویت، درصد آن باید یکی از مقادیر ۵۵، ۶۰، ۷۰، ۸۰، ۹۰ یا ۱۰۰ باشد.");

        var bottom = FindRate(PricingComponentKind.TircheRebarOption, request.BottomRebarCode, city, today);
        var top = FindRate(PricingComponentKind.TircheRebarOption, request.TopRebarCode, city, today);
        var zigzagRate = FindRate(PricingComponentKind.ZigzagWirePerKilogram, request.ZigzagCode, city, today)
            ?? FindRate(PricingComponentKind.ZigzagWirePerKilogram, "ZIGZAG-WIRE", city, today);
        var zigzagSpecification = GetZigzagSpecification(request.ZigzagCode);
        var heel = FindRate(PricingComponentKind.TircheHeelOption, request.HeelCode, city, today);
        if (bottom is null || top is null || zigzagRate is null || zigzagSpecification is null || heel is null)
            return PriceCalculationOutcome.Failure("یکی از نرخ‌های انتخاب‌شده برای امروز پیدا نشد.");
        var zigzagWeight = zigzagRate.KilogramsPerMeter ?? zigzagSpecification.KilogramsPerTirche;
        if (zigzagWeight is not > 0)
            return PriceCalculationOutcome.Failure("وزن مصرفی هر متر تیرچه برای این نوع زیگزاگ ثبت نشده است.");
        if (!zigzagRate.Unit.Equals("تومان/کیلوگرم", StringComparison.OrdinalIgnoreCase))
            return PriceCalculationOutcome.Failure("واحد نرخ زیگزاگ باید به‌ازای کیلوگرم باشد؛ نرخ روز را در پنل اصلاح کنید.");
        if (!ValidRebarRate(bottom) || !ValidRebarRate(top) || !heel.Unit.Equals("تومان/متر", StringComparison.OrdinalIgnoreCase))
            return PriceCalculationOutcome.Failure("واحد نرخ میلگرد و پاشنه باید به‌ازای متر باشد.");

        var selectedRates = new List<(PricingRate Rate, decimal Factor)> { (bottom, 2m), (top, 1m), (heel, 1m) };
        var reinforcementRates = new List<(PricingRate Rate, decimal Factor)>();
        foreach (var reinforcement in new[]
                 {
                     (request.Reinforcement1Code, request.Reinforcement1Percent),
                     (request.Reinforcement2Code, request.Reinforcement2Percent)
                 })
        {
            if (string.IsNullOrWhiteSpace(reinforcement.Item1))
                continue;

            var rate = FindRate(PricingComponentKind.TircheRebarOption, reinforcement.Item1, city, today);
            if (rate is null)
                return PriceCalculationOutcome.Failure("گزینهٔ میلگرد تقویتی برای امروز پیدا نشد.");
            if (!ValidRebarRate(rate))
                return PriceCalculationOutcome.Failure("واحد نرخ میلگرد باید به‌ازای متر باشد.");
            reinforcementRates.Add((rate, reinforcement.Item2 / 100m));
        }

        if (selectedRates.Select(item => item.Rate.Currency)
            .Append(zigzagRate.Currency)
            .Concat(reinforcementRates.Select(item => item.Rate.Currency))
            .Distinct(StringComparer.OrdinalIgnoreCase).Count() > 1)
            return PriceCalculationOutcome.Failure("واحد پول گزینه‌های انتخاب‌شده یکسان نیست.");
        var totalLength = request.LengthMeters * request.Quantity;
        var lines = selectedRates.Select(item => new PriceCalculationLine
        {
            PricingRateId = item.Rate.Id,
            Kind = item.Rate.Kind,
            SpecificationCode = item.Rate.SpecificationCode,
            TitleSnapshot = item.Rate.Title,
            UnitSnapshot = item.Rate.Unit,
            CurrencySnapshot = item.Rate.Currency,
            Quantity = decimal.Round(item.Factor * totalLength * RateQuantityFactor(item.Rate), 6, MidpointRounding.AwayFromZero),
            RateAmount = item.Rate.Amount,
            LineAmount = decimal.Round(item.Rate.Amount * item.Factor * totalLength * RateQuantityFactor(item.Rate), 2, MidpointRounding.AwayFromZero)
        }).ToList();

        foreach (var (rate, factor) in reinforcementRates)
        {
            lines.Add(new PriceCalculationLine
            {
                PricingRateId = rate.Id,
                Kind = rate.Kind,
                SpecificationCode = rate.SpecificationCode,
                TitleSnapshot = rate.Title,
                UnitSnapshot = rate.Unit,
                CurrencySnapshot = rate.Currency,
                Quantity = decimal.Round(factor * totalLength * RateQuantityFactor(rate), 6, MidpointRounding.AwayFromZero),
                RateAmount = rate.Amount,
                LineAmount = decimal.Round(rate.Amount * factor * totalLength * RateQuantityFactor(rate), 2, MidpointRounding.AwayFromZero)
            });
        }

        var zigzagKilograms = zigzagWeight.Value * totalLength;
        lines.Add(new PriceCalculationLine
        {
            PricingRateId = zigzagRate.Id,
            Kind = zigzagRate.Kind,
            SpecificationCode = zigzagSpecification.Code,
            TitleSnapshot = zigzagSpecification.Title,
            UnitSnapshot = "کیلوگرم",
            CurrencySnapshot = zigzagRate.Currency,
            Quantity = decimal.Round(zigzagKilograms, 6, MidpointRounding.AwayFromZero),
            RateAmount = zigzagRate.Amount,
            LineAmount = decimal.Round(zigzagRate.Amount * zigzagKilograms, 2, MidpointRounding.AwayFromZero)
        });

        var basePricePerMeter = selectedRates.Sum(item => item.Rate.Amount * item.Factor * RateQuantityFactor(item.Rate)) +
                                reinforcementRates.Sum(item => item.Rate.Amount * item.Factor * RateQuantityFactor(item.Rate)) +
                                zigzagRate.Amount * zigzagWeight.Value;

        lines.Add(new PriceCalculationLine
        {
            Kind = PricingComponentKind.OtherPerMeter,
            SpecificationCode = trussHeight.Code,
            TitleSnapshot = $"افزایش قیمت ارتفاع خرپا ({trussHeight.Title}، ضریب {trussHeight.Factor * 100:0}٪)",
            UnitSnapshot = "ضریب·متر",
            CurrencySnapshot = bottom.Currency,
            Quantity = decimal.Round(trussHeight.Factor * totalLength, 6, MidpointRounding.AwayFromZero),
            RateAmount = decimal.Round(basePricePerMeter, 2, MidpointRounding.AwayFromZero),
            LineAmount = decimal.Round(basePricePerMeter * trussHeight.Factor * totalLength, 2, MidpointRounding.AwayFromZero)
        });

        var exactTotalAmount = lines.Sum(item => item.LineAmount);
        var totalAmount = RoundUpToNextTomanThousand(exactTotalAmount);
        var roundingAmount = totalAmount - exactTotalAmount;
        if (roundingAmount > 0)
        {
            lines.Add(new PriceCalculationLine
            {
                Kind = PricingComponentKind.OtherPerMeter,
                SpecificationCode = "ROUND-UP-1000-TOMAN",
                TitleSnapshot = "گردکردن رو به بالای مبلغ برآورد",
                UnitSnapshot = "تومان",
                CurrencySnapshot = bottom.Currency,
                Quantity = 1m,
                RateAmount = roundingAmount,
                LineAmount = roundingAmount
            });
        }

        var calculation = new PriceCalculation
        {
            TrackingCode = CreateTrackingCode(),
            Mode = request.Mode,
            TircheProductId = product.Id,
            ProductCodeSnapshot = product.Code,
            ProductTitleSnapshot = product.Title,
            CurrencySnapshot = bottom.Currency,
            LengthMeters = request.LengthMeters,
            Quantity = request.Quantity,
            City = (request.City ?? string.Empty).Trim(),
            TotalAmount = totalAmount,
            AmountPerMeter = RoundUpToNextTomanThousand(exactTotalAmount / totalLength),
            AmountPerPiece = RoundUpToNextTomanThousand(exactTotalAmount / request.Quantity),
            CalculatedAtUtc = DateTime.UtcNow,
            Lines = lines
        };

        db.Set<PriceCalculation>().Add(calculation);
        db.Save();
        return PriceCalculationOutcome.Success(calculation);
    }

    private static bool ValidRebarRate(PricingRate rate) =>
        rate.Unit.Equals("تومان/متر", StringComparison.OrdinalIgnoreCase) ||
        (rate.Unit.Equals("تومان/کیلوگرم", StringComparison.OrdinalIgnoreCase) && rate.KilogramsPerMeter is > 0);

    private static decimal RateQuantityFactor(PricingRate rate) =>
        rate.Kind == PricingComponentKind.TircheRebarOption && rate.Unit.Equals("تومان/کیلوگرم", StringComparison.OrdinalIgnoreCase)
            ? rate.KilogramsPerMeter ?? 0 : 1m;

    private static bool IsValidReinforcement(string code, int percent) =>
        string.IsNullOrWhiteSpace(code) ? percent == 0 : percent is 55 or 60 or 70 or 80 or 90 or 100;

    private static decimal RoundUpToNextTomanThousand(decimal amount) =>
        decimal.Ceiling(amount / 1000m) * 1000m;

    private PricingRate? FindRate(PricingComponentKind kind, string specificationCode, string city, DateOnly today)
    {
        if (string.IsNullOrWhiteSpace(specificationCode))
            return null;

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
