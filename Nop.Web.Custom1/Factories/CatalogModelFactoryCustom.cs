using Newtonsoft.Json;
using Nop.Core;
using Nop.Core.Caching;
using Nop.Core.Domain.Catalog;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Forums;
using Nop.Core.Domain.Media;
using Nop.Core.Domain.Seo;
using Nop.Core.Domain.Vendors;
using Nop.Core.Events;
using Nop.Services.Catalog;
using Nop.Services.Common;
using Nop.Services.Customers;
using Nop.Services.Directory;
using Nop.Services.FilterLevels;
using Nop.Services.Localization;
using Nop.Services.Media;
using Nop.Services.Seo;
using Nop.Services.Vendors;
using Nop.Web.Custom1.Factories;
using Nop.Web.Framework.Mvc.Routing;
using Nop.Web.Models.Catalog;

namespace Nop.Web.Factories;

    public partial class CatalogModelFactoryCustom : CatalogModelFactory
    {
        #region Fields

        protected new readonly CatalogSettings _catalogSettings;
        protected new readonly CustomerSettings _customerSettings;
        protected new readonly ForumSettings _forumSettings;
        protected new readonly ICategoryService _categoryService;
        protected new readonly ICategoryTemplateService _categoryTemplateService;
        protected new readonly ICurrencyService _currencyService;
        protected new readonly ICustomerService _customerService;
        protected new readonly IEventPublisher _eventPublisher;
        protected new readonly IFilterLevelValueService _filterLevelValueService;
        protected new readonly IGenericAttributeService _genericAttributeService;
        protected new readonly IHttpContextAccessor _httpContextAccessor;
        protected new readonly IJsonLdModelFactory _jsonLdModelFactory;
        protected new readonly ILocalizationService _localizationService;
        protected new readonly IManufacturerService _manufacturerService;
        protected new readonly IManufacturerTemplateService _manufacturerTemplateService;
        protected new readonly INopUrlHelper _nopUrlHelper;
        protected new readonly IPictureService _pictureService;
        protected new readonly IProductModelFactory _productModelFactory;
        protected new readonly IProductReviewService _productReviewService;
        protected new readonly IProductService _productService;
        protected new readonly IProductTagService _productTagService;
        protected new readonly ISearchTermService _searchTermService;
        protected new readonly ISpecificationAttributeService _specificationAttributeService;
        protected new readonly IStaticCacheManager _staticCacheManager;
        protected new readonly IStoreContext _storeContext;
        protected new readonly IUrlRecordService _urlRecordService;
        protected new readonly IVendorService _vendorService;
        protected new readonly IWebHelper _webHelper;
        protected new readonly IWorkContext _workContext;
        protected new readonly MediaSettings _mediaSettings;
        protected new readonly SeoSettings _seoSettings;
        protected new readonly VendorSettings _vendorSettings;
        private static readonly char[] _separator = [',', ' '];

        #endregion

        #region Ctor

        public CatalogModelFactoryCustom(CatalogSettings catalogSettings,
            CustomerSettings customerSettings, ForumSettings forumSettings,
            ICategoryService categoryService, ICategoryTemplateService categoryTemplateService,
            ICurrencyService currencyService, ICustomerService customerService,
            IEventPublisher eventPublisher, IFilterLevelValueService filterLevelValueService,
            IGenericAttributeService genericAttributeService, IHttpContextAccessor httpContextAccessor,
            IJsonLdModelFactory jsonLdModelFactory, ILocalizationService localizationService,
            IManufacturerService manufacturerService, IManufacturerTemplateService manufacturerTemplateService,
            INopUrlHelper nopUrlHelper, IPictureService pictureService, IProductModelFactory productModelFactory,
            IProductReviewService productReviewService, IProductService productService,
            IProductTagService productTagService, ISearchTermService searchTermService,
            ISpecificationAttributeService specificationAttributeService, IStaticCacheManager staticCacheManager,
            IStoreContext storeContext, IUrlRecordService urlRecordService, IVendorService vendorService,
            IWebHelper webHelper, IWorkContext workContext, MediaSettings mediaSettings,
            SeoSettings seoSettings, VendorSettings vendorSettings) 
        : base(catalogSettings, customerSettings, forumSettings, categoryService,
            categoryTemplateService, currencyService, customerService, eventPublisher,
            filterLevelValueService, genericAttributeService, httpContextAccessor,
            jsonLdModelFactory, localizationService, manufacturerService, manufacturerTemplateService,
            nopUrlHelper, pictureService, productModelFactory, productReviewService, productService,
            productTagService, searchTermService, specificationAttributeService, staticCacheManager,
            storeContext, urlRecordService, vendorService, webHelper, workContext, mediaSettings,
            seoSettings, vendorSettings)
    {
            _catalogSettings = catalogSettings;
            _customerSettings = customerSettings;
            _forumSettings = forumSettings;
            _categoryService = categoryService;
            _categoryTemplateService = categoryTemplateService;
            _currencyService = currencyService;
            _customerService = customerService;
            _eventPublisher = eventPublisher;
            _filterLevelValueService = filterLevelValueService;
            _genericAttributeService = genericAttributeService;
            _httpContextAccessor = httpContextAccessor;
            _jsonLdModelFactory = jsonLdModelFactory;
            _localizationService = localizationService;
            _manufacturerService = manufacturerService;
            _manufacturerTemplateService = manufacturerTemplateService;
            _nopUrlHelper = nopUrlHelper;
            _pictureService = pictureService;
            _productModelFactory = productModelFactory;
            _productReviewService = productReviewService;
            _productService = productService;
            _productTagService = productTagService;
            _searchTermService = searchTermService;
            _specificationAttributeService = specificationAttributeService;
            _staticCacheManager = staticCacheManager;
            _storeContext = storeContext;
            _urlRecordService = urlRecordService;
            _vendorService = vendorService;
            _webHelper = webHelper;
            _workContext = workContext;
            _mediaSettings = mediaSettings;
            _seoSettings = seoSettings;
            _vendorSettings = vendorSettings;
        }

        #endregion

        /// <summary>
        /// Prepare category model
        /// </summary>
        /// <param name="category">Category</param>
        /// <param name="command">Model to get the catalog products</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the category model
        /// </returns>
        public override async Task<CategoryModel> PrepareCategoryModelAsync(Category category, CatalogProductsCommand command)
        {
            ArgumentNullException.ThrowIfNull(category);

            ArgumentNullException.ThrowIfNull(command);

            var model = new CategoryModel
            {
                Id = category.Id,
                Name = await _localizationService.GetLocalizedAsync(category, x => x.Name),
                Description = await _localizationService.GetLocalizedAsync(category, x => x.Description),
                MetaKeywords = await _localizationService.GetLocalizedAsync(category, x => x.MetaKeywords),
                MetaDescription = await _localizationService.GetLocalizedAsync(category, x => x.MetaDescription),
                MetaTitle = await _localizationService.GetLocalizedAsync(category, x => x.MetaTitle),
                SeName = await _urlRecordService.GetSeNameAsync(category),
                CatalogProductsModel = !_catalogSettings.ShowMasterProductsOnly ? await PrepareCategoryProductsModelAsync(category, command) : await PrepareCategoryMasterProductsModelAsync(category, command),
                PictureModel = await PrepareCategoryPictureModelAsync(category)
            };

            //category breadcrumb
            if (_catalogSettings.CategoryBreadcrumbEnabled)
            {
                model.DisplayCategoryBreadcrumb = true;

                model.CategoryBreadcrumb = await (await _categoryService.GetCategoryBreadCrumbAsync(category)).SelectAwait(async catBr =>
                    new CategoryModel
                    {
                        Id = catBr.Id,
                        Name = await _localizationService.GetLocalizedAsync(catBr, x => x.Name),
                        SeName = await _urlRecordService.GetSeNameAsync(catBr)
                    }).ToListAsync();

                if (_seoSettings.MicrodataEnabled)
                {
                    var categoryBreadcrumb = model.CategoryBreadcrumb.Select(c => new CategorySimpleModel { Id = c.Id, Name = c.Name, SeName = c.SeName }).ToList();
                    var jsonLdModel = await _jsonLdModelFactory.PrepareJsonLdCategoryBreadcrumbAsync(categoryBreadcrumb);
                    model.JsonLd = JsonConvert
                        .SerializeObject(jsonLdModel, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });
                }
            }

            //subcategories
            model.SubCategories = await (await _categoryService.GetAllCategoriesByParentCategoryIdAsync(category.Id))
                .SelectAwait(async curCategory =>
                {
                    return new CategoryModel.SubCategoryModel
                    {
                        Id = curCategory.Id,
                        Name = await _localizationService.GetLocalizedAsync(curCategory, y => y.Name),
                        SeName = await _urlRecordService.GetSeNameAsync(curCategory),
                        Description = await _localizationService.GetLocalizedAsync(curCategory, y => y.Description),
                        PictureModel = await PrepareCategoryPictureModelAsync(curCategory)
                    };
                }).ToListAsync();

            //featured products
            if (!_catalogSettings.IgnoreFeaturedProducts)
            {
                var currentStore = await _storeContext.GetCurrentStoreAsync();
                var featuredProducts = await _productService.GetCategoryFeaturedProductsAsync(category.Id, currentStore.Id);
                if (featuredProducts != null)
                   model.FeaturedProducts = (await _productModelFactory.PrepareProductOverviewModelsAsync(featuredProducts)).ToList();
            }
            return model;
        }

    /// <summary>
    /// Prepares the category products model
    /// </summary>
    /// <param name="category">Category</param>
    /// <param name="command">Model to get the catalog products</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the category products model
    /// </returns>
    public virtual async Task<CatalogProductsModel> PrepareCategoryMasterProductsModelAsync(Category category, CatalogProductsCommand command)
    {
        ArgumentNullException.ThrowIfNull(category);

        ArgumentNullException.ThrowIfNull(command);

        var model = new CatalogProductsModel
        {
            UseAjaxLoading = _catalogSettings.UseAjaxCatalogProductsLoading
        };

        var currentStore = await _storeContext.GetCurrentStoreAsync();

        //sorting
        await PrepareSortingOptionsAsync(model, command);
        //view mode
        await PrepareViewModesAsync(model, command);
        //page size
        await PreparePageSizeOptionsAsync(model, command, category.AllowCustomersToSelectPageSize,
            category.PageSizeOptions, category.PageSize);

        var categoryIds = new List<int> { category.Id };

        //include subcategories
        if (_catalogSettings.ShowProductsFromSubcategories)
            categoryIds.AddRange(await _categoryService.GetChildCategoryIdsAsync(category.Id, currentStore.Id));

        //price range
        PriceRangeModel selectedPriceRange = null;
        if (_catalogSettings.EnablePriceRangeFiltering && category.PriceRangeFiltering)
        {
            selectedPriceRange = await GetConvertedPriceRangeAsync(command);

            PriceRangeModel availablePriceRange = null;
            if (!category.ManuallyPriceRange)
            {
                async Task<decimal?> getProductPriceAsync(ProductSortingEnum orderBy)
                {
                    var products = await _productService.SearchProductsAsync(0, 1,
                        categoryIds: categoryIds,
                        storeId: currentStore.Id,
                        visibleIndividuallyOnly: true,
                        excludeFeaturedProducts: !_catalogSettings.IgnoreFeaturedProducts && !_catalogSettings.IncludeFeaturedProductsInNormalLists,
                        orderBy: orderBy);

                    return products?.FirstOrDefault()?.Price ?? 0;
                }

                availablePriceRange = new PriceRangeModel
                {
                    From = await getProductPriceAsync(ProductSortingEnum.PriceAsc),
                    To = await getProductPriceAsync(ProductSortingEnum.PriceDesc)
                };
            }
            else
            {
                availablePriceRange = new PriceRangeModel
                {
                    From = category.PriceFrom,
                    To = category.PriceTo
                };
            }

            model.PriceRangeFilter = await PreparePriceRangeFilterAsync(selectedPriceRange, availablePriceRange);
        }

        //filterable options
        var filterableOptions = await _specificationAttributeService
            .GetFiltrableSpecificationAttributeOptionsByCategoryIdAsync(category.Id);

        if (_catalogSettings.EnableSpecificationAttributeFiltering)
        {
            model.SpecificationFilter = await PrepareSpecificationFilterModel(command.Specs, filterableOptions);
        }

        //filterable manufacturers
        if (_catalogSettings.EnableManufacturerFiltering)
        {
            var manufacturers = await _manufacturerService.GetManufacturersByCategoryIdAsync(category.Id);

            model.ManufacturerFilter = await PrepareManufacturerFilterModel(command.Ms, manufacturers);
        }

        var filteredSpecs = command.Specs is null ? null : filterableOptions.Where(fo => command.Specs.Contains(fo.Id)).ToList();

        //products
        var products = await _productService.SearchProductsAsync(
            command.PageNumber - 1,
            command.PageSize,
            categoryIds: categoryIds,
            storeId: currentStore.Id,
            visibleIndividuallyOnly: true,
            excludeFeaturedProducts: !_catalogSettings.IgnoreFeaturedProducts && !_catalogSettings.IncludeFeaturedProductsInNormalLists,
            priceMin: selectedPriceRange?.From,
            priceMax: selectedPriceRange?.To,
            manufacturerIds: command.Ms,
            filteredSpecOptions: filteredSpecs,
            orderBy: (ProductSortingEnum)command.OrderBy);

        var isFiltering = filterableOptions.Any() || selectedPriceRange?.From is not null;
        await PrepareCatalogProductsAsync(model, products, isFiltering);

        return model;
    }

}
