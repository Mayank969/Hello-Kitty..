using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Services.Catalog;
using Nop.Services.Orders;
using Nop.Web.Framework.Components;

namespace Nop.Plugin.CustomRelatedProducts.Components;

public class CustomRelatedProductsViewComponent : NopViewComponent
{
    private readonly IShoppingCartService _shoppingCartService;
    private readonly IWorkContext _workContext;
    private readonly ICategoryService _categoryService;


    public CustomRelatedProductsViewComponent(IShoppingCartService shoppingCartService, IWorkContext workContext, ICategoryService categoryService)
    {
        _shoppingCartService = shoppingCartService;
        _workContext = workContext;
        _categoryService = categoryService;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var customer = await _workContext.GetCurrentCustomerAsync();

        var cartItems = await _shoppingCartService.GetShoppingCartAsync(customer);

        var productIds = cartItems.Select(x => x.ProductId).Distinct().ToList();

        var categoryIds = new HashSet<int>();

        foreach (var productId in productIds)
        {
            var productCategories = await _categoryService.GetProductCategoriesByProductIdAsync(productId);

            foreach (var productCategory in productCategories)
            {
                categoryIds.Add(productCategory.CategoryId);
            }
        }
        return View("~/Plugins/Misc.CustomRelatedProducts/Views/Shared/Components/CustomRelatedProducts/Default.cshtml");
    }
}

