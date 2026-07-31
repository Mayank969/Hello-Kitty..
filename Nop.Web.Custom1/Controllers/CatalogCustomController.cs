using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Core.Domain.Catalog;
using Nop.Core.Domain.FilterLevels;
using Nop.Core.Domain.Media;
using Nop.Core.Domain.Vendors;
using Nop.Services.Catalog;
using Nop.Services.Common;
using Nop.Services.FilterLevels;
using Nop.Services.Localization;
using Nop.Services.Logging;
using Nop.Services.Security;
using Nop.Services.Stores;
using Nop.Services.Vendors;
using Nop.Web.Controllers;
using Nop.Web.Factories;
using Nop.Web.Framework;
using Nop.Web.Framework.Mvc.Filters;
using Nop.Web.Framework.Mvc.Routing;
using Nop.Web.Models.Catalog;

namespace Nop.Web.Custom1.Controllers;

public partial class CatalogCustomController : CatalogController
{
    #region Fields

    protected new readonly CatalogSettings _catalogSettings;
    protected new readonly IAclService _aclService;
    protected new readonly ICatalogModelFactory _catalogModelFactory;
    protected new readonly ICategoryService _categoryService;
    protected new readonly ICustomerActivityService _customerActivityService;
    protected new readonly IFilterLevelValueModelFactory _filterLevelValueModelFactory;
    protected new readonly IFilterLevelValueService _filterLevelValueService;
    protected new readonly IGenericAttributeService _genericAttributeService;
    protected new readonly ILocalizationService _localizationService;
    protected new readonly IManufacturerService _manufacturerService;
    protected new readonly INopUrlHelper _nopUrlHelper;
    protected new readonly IPermissionService _permissionService;
    protected new readonly IProductModelFactory _productModelFactory;
    protected new readonly IProductService _productService;
    protected new readonly IProductTagService _productTagService;
    protected new readonly IStoreContext _storeContext;
    protected new readonly IStoreMappingService _storeMappingService;
    protected new readonly IVendorService _vendorService;
    protected new readonly IWebHelper _webHelper;
    protected new readonly IWorkContext _workContext;
    protected new readonly FilterLevelSettings _filterLevelSettings;
    protected new readonly MediaSettings _mediaSettings;
    protected new readonly VendorSettings _vendorSettings;

    #endregion

    #region Ctor

    public CatalogCustomController(CatalogSettings catalogSettings, IAclService aclService, 
        ICatalogModelFactory catalogModelFactory, ICategoryService categoryService, ICustomerActivityService customerActivityService, 
        IFilterLevelValueModelFactory filterLevelValueModelFactory, IFilterLevelValueService filterLevelValueService, 
        IGenericAttributeService genericAttributeService, ILocalizationService localizationService,
        IManufacturerService manufacturerService, INopUrlHelper nopUrlHelper, IPermissionService permissionService,
        IProductModelFactory productModelFactory, IProductService productService, IProductTagService productTagService,
        IStoreContext storeContext, IStoreMappingService storeMappingService, IVendorService vendorService,
        IWebHelper webHelper, IWorkContext workContext, FilterLevelSettings filterLevelSettings, MediaSettings mediaSettings,
        VendorSettings vendorSettings) : base (catalogSettings, aclService, catalogModelFactory, categoryService, customerActivityService,
            filterLevelValueModelFactory, filterLevelValueService, genericAttributeService, localizationService, manufacturerService,
            nopUrlHelper, permissionService, productModelFactory, productService, productTagService, storeContext, storeMappingService, 
            vendorService, webHelper, workContext, filterLevelSettings, mediaSettings, vendorSettings)
    {
        _catalogSettings = catalogSettings;
        _aclService = aclService;
        _catalogModelFactory = catalogModelFactory;
        _categoryService = categoryService;
        _customerActivityService = customerActivityService;
        _filterLevelValueModelFactory = filterLevelValueModelFactory;
        _filterLevelValueService = filterLevelValueService;
        _genericAttributeService = genericAttributeService;
        _localizationService = localizationService;
        _manufacturerService = manufacturerService;
        _nopUrlHelper = nopUrlHelper;
        _permissionService = permissionService;
        _productModelFactory = productModelFactory;
        _productService = productService;
        _productTagService = productTagService;
        _storeContext = storeContext;
        _storeMappingService = storeMappingService;
        _vendorService = vendorService;
        _webHelper = webHelper;
        _workContext = workContext;
        _filterLevelSettings = filterLevelSettings;
        _mediaSettings = mediaSettings;
        _vendorSettings = vendorSettings;
    }

    #endregion

    [SaveLastContinueShoppingPage]
    public override async Task<IActionResult> Category(int categoryId, CatalogProductsCommand command)
    {
        var category = await _categoryService.GetCategoryByIdAsync(categoryId);

        if (!await CheckCategoryAvailabilityAsync(category))
            return InvokeHttp404();

        //display "edit" (manage) link
        if (await _permissionService.AuthorizeAsync(StandardPermission.Security.ACCESS_ADMIN_PANEL) && await _permissionService.AuthorizeAsync(StandardPermission.Catalog.CATEGORIES_VIEW))
            DisplayEditLink(Url.Action("Edit", "Category", new { id = category.Id, area = AreaNames.ADMIN }));

        //activity log
        await _customerActivityService.InsertActivityAsync("PublicStore.ViewCategory",
            string.Format(await _localizationService.GetResourceAsync("ActivityLog.PublicStore.ViewCategory"), category.Name), category);

        //model
        var model = await _catalogModelFactory.PrepareCategoryModelAsync(category, command);

        //template
        var templateViewPath = await _catalogModelFactory.PrepareCategoryTemplateViewPathAsync(category.CategoryTemplateId);
        return View(templateViewPath, model);
    }

}