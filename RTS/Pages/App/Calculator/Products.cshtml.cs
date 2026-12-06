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
        return Page();
    }

    public IActionResult OnPostSave()
    {
        Product.SalesUnit = "متر";
        if (!ModelState.IsValid)
        {
            LoadProducts();
            return Page();
        }

        try
        {
            IReadOnlyCollection<ProductRecipeComponent> recipe = Product.Id > 0
                ? pricingService.GetRecipe(Product.Id)
                : Array.Empty<ProductRecipeComponent>();
            pricingService.SaveProduct(Product, recipe);
            TempData["SuccessMessage"] = "مشخصات تیرچه ذخیره شد.";
            return RedirectToPage();
        }
        catch (InvalidOperationException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            LoadProducts();
            return Page();
        }
    }

    private void LoadProducts() => Products = pricingService.GetProductsForManagement();
}
