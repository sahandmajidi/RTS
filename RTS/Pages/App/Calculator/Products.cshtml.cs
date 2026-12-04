using System.ComponentModel.DataAnnotations;
using Entities.Pricing;
using Microsoft.AspNetCore.Mvc;
using Services.Pricing;

namespace RTS.Pages.App.Calculator;

public sealed class ProductsModel(IRtsPricingService pricingService) : RtsPermissionPageModel
{
    protected override string RequiredPermission => "rts.pricing.manage";

    [BindProperty(SupportsGet = true)]
    public int? EditId { get; set; }

    [BindProperty]
    public TircheProduct Product { get; set; } = new();

    [BindProperty]
    public List<RecipeInput> Recipe { get; set; } = CreateEmptyRecipe();

    public IReadOnlyList<TircheProduct> Products { get; private set; } = [];

    public IActionResult OnGet()
    {
        LoadProducts();
        if (EditId is not int editId)
            return Page();

        var product = pricingService.GetProductForManagement(editId);
        if (product is null)
            return NotFound();

        Product = product;
        Recipe = pricingService.GetRecipe(editId).Select(item => new RecipeInput
        {
            Kind = item.Kind,
            Basis = item.ConsumptionBasis,
            SpecificationCode = item.SpecificationCode,
            Title = item.Title,
            Unit = item.Unit,
            QuantityPerMeter = item.QuantityPerMeter,
            WastePercent = item.WastePercent
        }).ToList();
        EnsureRecipeRows();
        return Page();
    }

    public IActionResult OnPostSave()
    {
        ValidateRecipe();
        if (!ModelState.IsValid)
        {
            LoadProducts();
            return Page();
        }

        try
        {
            var components = Recipe
                .Where(item => !string.IsNullOrWhiteSpace(item.SpecificationCode))
                .Select((item, index) => new ProductRecipeComponent
                {
                    Kind = item.Kind,
                    ConsumptionBasis = item.Basis,
                    SpecificationCode = item.SpecificationCode,
                    Title = item.Title,
                    Unit = item.Unit,
                    QuantityPerMeter = item.QuantityPerMeter,
                    WastePercent = item.WastePercent,
                    SortOrder = index * 10
                })
                .ToArray();

            pricingService.SaveProduct(Product, components);
            TempData["SuccessMessage"] = "محصول و recipe آن ذخیره شد.";
            return RedirectToPage();
        }
        catch (InvalidOperationException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            LoadProducts();
            return Page();
        }
    }

    public IActionResult OnPostNew()
    {
        return RedirectToPage(new { editId = (int?)null });
    }

    private void ValidateRecipe()
    {
        if (string.IsNullOrWhiteSpace(Product.Code))
            return;

        for (var index = 0; index < Recipe.Count; index++)
        {
            var line = Recipe[index];
            var hasAnyValue = !string.IsNullOrWhiteSpace(line.SpecificationCode) ||
                              !string.IsNullOrWhiteSpace(line.Title) ||
                              !string.IsNullOrWhiteSpace(line.Unit) ||
                              line.QuantityPerMeter != 0 || line.WastePercent != 0;
            if (!hasAnyValue)
                continue;

            if (!Enum.IsDefined(line.Kind) || line.Kind == PricingComponentKind.PurchasePerMeter)
                ModelState.AddModelError($"Recipe[{index}].Kind", "نوع جزء recipe معتبر نیست.");
            if (!Enum.IsDefined(line.Basis))
                ModelState.AddModelError($"Recipe[{index}].Basis", "مبنای مصرف معتبر نیست.");
            if (string.IsNullOrWhiteSpace(line.SpecificationCode))
                ModelState.AddModelError($"Recipe[{index}].SpecificationCode", "کد مشخصات الزامی است.");
            if (string.IsNullOrWhiteSpace(line.Title))
                ModelState.AddModelError($"Recipe[{index}].Title", "عنوان جزء الزامی است.");
            if (string.IsNullOrWhiteSpace(line.Unit))
                ModelState.AddModelError($"Recipe[{index}].Unit", "واحد مصرف الزامی است.");
            if (line.QuantityPerMeter <= 0)
                ModelState.AddModelError($"Recipe[{index}].QuantityPerMeter", "مقدار مصرف در مبنای انتخابی باید بزرگ‌تر از صفر باشد.");
            if (line.WastePercent is < 0 or > 100)
                ModelState.AddModelError($"Recipe[{index}].WastePercent", "پرت باید بین صفر تا ۱۰۰ درصد باشد.");
        }
    }

    private void LoadProducts() => Products = pricingService.GetProductsForManagement();

    private void EnsureRecipeRows()
    {
        while (Recipe.Count < 8)
            Recipe.Add(new RecipeInput());
    }

    private static List<RecipeInput> CreateEmptyRecipe() => Enumerable.Range(0, 8)
        .Select(_ => new RecipeInput())
        .ToList();

    public sealed class RecipeInput
    {
        public PricingComponentKind Kind { get; set; } = PricingComponentKind.RebarPerKilogram;
        public PricingConsumptionBasis Basis { get; set; } = PricingConsumptionBasis.PerMeter;

        [StringLength(60)]
        public string SpecificationCode { get; set; } = string.Empty;

        [StringLength(160)]
        public string Title { get; set; } = string.Empty;

        [StringLength(30)]
        public string Unit { get; set; } = string.Empty;

        public decimal QuantityPerMeter { get; set; }
        public decimal WastePercent { get; set; }
    }
}
