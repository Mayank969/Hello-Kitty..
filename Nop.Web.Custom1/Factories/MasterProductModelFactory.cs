using System.Net;
using Nop.Core;
using Nop.Core.Caching;
using Nop.Core.Domain.Catalog;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Media;
using Nop.Core.Domain.Orders;
using Nop.Core.Domain.Security;
using Nop.Core.Domain.Seo;
using Nop.Core.Domain.Shipping;
using Nop.Core.Domain.Stores;
using Nop.Core.Domain.Vendors;
using Nop.Services.Catalog;
using Nop.Services.Common;
using Nop.Services.Customers;
using Nop.Services.Directory;
using Nop.Services.Helpers;
using Nop.Services.Localization;
using Nop.Services.Media;
using Nop.Services.Orders;
using Nop.Services.Security;
using Nop.Services.Seo;
using Nop.Services.Shipping.Date;
using Nop.Services.Stores;
using Nop.Services.Tax;
using Nop.Services.Vendors;
using Nop.Web.Areas.Admin.Factories;
using Nop.Web.Factories;
using Nop.Web.Infrastructure.Cache;
using Nop.Web.Models.Catalog;
using Nop.Web.Models.Media;
using Nop.Web.Models.ShoppingCart;
using IShoppingCartModelFactory = Nop.Web.Areas.Admin.Factories.IShoppingCartModelFactory;

namespace Nop.Web.Custom1.Factories;

public partial class MasterProductModelFactory  : IMasterProductModelFactory
{

        #region Fields

        protected readonly CaptchaSettings _captchaSettings;
        protected readonly CatalogSettings _catalogSettings;
        protected readonly CustomerSettings _customerSettings;
        protected readonly ICategoryService _categoryService;
        protected readonly ICurrencyService _currencyService;
        protected readonly ICustomerService _customerService;
        protected readonly ICustomWishlistService _customWishlistService;
        protected readonly IDateRangeService _dateRangeService;
        protected readonly IDateTimeHelper _dateTimeHelper;
        protected readonly IDownloadService _downloadService;
        protected readonly IGenericAttributeService _genericAttributeService;
        protected readonly IJsonLdModelFactory _jsonLdModelFactory;
        protected readonly ILocalizationService _localizationService;
        protected readonly IManufacturerService _manufacturerService;
        protected readonly IPermissionService _permissionService;
        protected readonly IPictureService _pictureService;
        protected readonly IPriceCalculationService _priceCalculationService;
        protected readonly IPriceFormatter _priceFormatter;
        protected readonly IProductAttributeParser _productAttributeParser;
        protected readonly IProductAttributeService _productAttributeService;
        protected readonly IProductReviewService _productReviewService;
        protected readonly IProductService _productService;
        protected readonly IProductTagService _productTagService;
        protected readonly IProductTemplateService _productTemplateService;
        protected readonly IReviewTypeService _reviewTypeService;
        protected readonly IShoppingCartService _shoppingCartService;
        protected readonly ISpecificationAttributeService _specificationAttributeService;
        protected readonly IStaticCacheManager _staticCacheManager;
        protected readonly IStoreContext _storeContext;
        protected readonly IStoreService _storeService;
        protected readonly IShoppingCartModelFactory _shoppingCartModelFactory;
        protected readonly ITaxService _taxService;
        protected readonly IUrlRecordService _urlRecordService;
        protected readonly IVendorService _vendorService;
        protected readonly IVideoService _videoService;
        protected readonly IWebHelper _webHelper;
        protected readonly IWorkContext _workContext;
        protected readonly MediaSettings _mediaSettings;
        protected readonly OrderSettings _orderSettings;
        protected readonly SeoSettings _seoSettings;
        protected readonly ShippingSettings _shippingSettings;
        protected readonly VendorSettings _vendorSettings;
        private static readonly char[] _separator = [','];

        #endregion

        #region Ctor

        public MasterProductModelFactory(CaptchaSettings captchaSettings,
            CatalogSettings catalogSettings, CustomerSettings customerSettings,
            ICategoryService categoryService, ICurrencyService currencyService,
            ICustomerService customerService, ICustomWishlistService customWishlistService,
            IDateRangeService dateRangeService, IDateTimeHelper dateTimeHelper,
            IDownloadService downloadService, IGenericAttributeService genericAttributeService,
            IJsonLdModelFactory jsonLdModelFactory, ILocalizationService localizationService,
            IManufacturerService manufacturerService, IPermissionService permissionService,
            IPictureService pictureService, IPriceCalculationService priceCalculationService,
            IPriceFormatter priceFormatter, IProductAttributeParser productAttributeParser,
            IProductAttributeService productAttributeService, IProductReviewService productReviewService,
            IProductService productService, IProductTagService productTagService,
            IProductTemplateService productTemplateService, IReviewTypeService reviewTypeService,
            IShoppingCartService shoppingCartService, ISpecificationAttributeService specificationAttributeService,
            IStaticCacheManager staticCacheManager, IStoreContext storeContext,
            IStoreService storeService, IShoppingCartModelFactory shoppingCartModelFactory,
            ITaxService taxService, IUrlRecordService urlRecordService,
            IVendorService vendorService, IVideoService videoService,
            IWebHelper webHelper, IWorkContext workContext, MediaSettings mediaSettings,
            OrderSettings orderSettings, SeoSettings seoSettings, 
            ShippingSettings shippingSettings, VendorSettings vendorSettings) 
    {
        _captchaSettings = captchaSettings;
        _catalogSettings = catalogSettings;
        _customerSettings = customerSettings;
        _categoryService = categoryService;
        _currencyService = currencyService;
        _customerService = customerService;
        _customWishlistService = customWishlistService;
        _dateRangeService = dateRangeService;
        _dateTimeHelper = dateTimeHelper;
        _downloadService = downloadService;
        _genericAttributeService = genericAttributeService;
        _jsonLdModelFactory = jsonLdModelFactory;
        _localizationService = localizationService;
        _manufacturerService = manufacturerService;
        _permissionService = permissionService;
        _pictureService = pictureService;
        _priceCalculationService = priceCalculationService;
        _priceFormatter = priceFormatter;
        _productAttributeParser = productAttributeParser;
        _productAttributeService = productAttributeService;
        _productReviewService = productReviewService;
        _productService = productService;
        _productTagService = productTagService;
        _productTemplateService = productTemplateService;
        _reviewTypeService = reviewTypeService;
        _shoppingCartService = shoppingCartService;
        _specificationAttributeService = specificationAttributeService;
        _staticCacheManager = staticCacheManager;
        _storeContext = storeContext;
        _storeService = storeService;
        _shoppingCartModelFactory = shoppingCartModelFactory;
        _taxService = taxService;
        _urlRecordService = urlRecordService;
        _vendorService = vendorService;
        _webHelper = webHelper;
        _workContext = workContext;
        _mediaSettings = mediaSettings;
        _orderSettings = orderSettings;
        _seoSettings = seoSettings;
        _shippingSettings = shippingSettings;
        _vendorSettings = vendorSettings;
        _videoService = videoService;
    }

        #endregion

        /// <summary>
        /// Prepare the product overview models
        /// </summary>
        /// <param name="products">Collection of products</param>
        /// <param name="preparePriceModel">Whether to prepare the price model</param>
        /// <param name="preparePictureModel">Whether to prepare the picture model</param>
        /// <param name="productThumbPictureSize">Product thumb picture size (longest side); pass null to use the default value of media settings</param>
        /// <param name="prepareSpecificationAttributes">Whether to prepare the specification attribute models</param>
        /// <param name="forceRedirectionAfterAddingToCart">Whether to force redirection after adding to cart</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the collection of product overview model
        /// </returns>
        public virtual async Task<IEnumerable<ProductOverviewModel>> PrepareMasterProductOverviewModelsAsync(IEnumerable<Product> products,
            bool preparePriceModel = true, bool preparePictureModel = true,
            int? productThumbPictureSize = null, bool prepareSpecificationAttributes = false,
            bool forceRedirectionAfterAddingToCart = false)
        {
            ArgumentNullException.ThrowIfNull(products);

            var models = new List<ProductOverviewModel>();
            foreach (var product in products)
            {
                var model = new ProductOverviewModel
                {
                    Id = product.Id,
                    Name = await _localizationService.GetLocalizedAsync(product, x => x.Name),
                    ShortDescription = await _localizationService.GetLocalizedAsync(product, x => x.ShortDescription),
                    FullDescription = await _localizationService.GetLocalizedAsync(product, x => x.FullDescription),
                    SeName = await _urlRecordService.GetSeNameAsync(product),
                    Sku = product.Sku,
                    ProductType = product.ProductType,
                    MarkAsNew = product.MarkAsNew &&
                                (!product.MarkAsNewStartDateTimeUtc.HasValue || product.MarkAsNewStartDateTimeUtc.Value < DateTime.UtcNow) &&
                                (!product.MarkAsNewEndDateTimeUtc.HasValue || product.MarkAsNewEndDateTimeUtc.Value > DateTime.UtcNow)
                };

                //price
                if (preparePriceModel)
                {
                    model.ProductPrice = await PrepareMasterProductPriceModelAsync(product, true, forceRedirectionAfterAddingToCart);
                }

                //picture
                if (preparePictureModel)
                {
                    model.PictureModels = await PrepareMasterProductOverviewPicturesModelAsync(product, productThumbPictureSize);
                }

                //specs
                if (prepareSpecificationAttributes)
                {
                    model.ProductSpecificationModel = await PrepareMasterProductSpecificationModelAsync(product);
                }

                //reviews
                model.ReviewOverviewModel = await PrepareMasterProductReviewOverviewModelAsync(product);

                //custom wishlist items
                model.ProductToWishlist = await PrepareMasterProductToWishlistModelAsync(product);

                models.Add(model);
            }

            return models;
        }

    /// <summary>
    /// Prepare the product price model
    /// </summary>
    /// <param name="product">Product</param>
    /// <param name="addPriceRangeFrom">Indicates whether to add a price range information</param>
    /// <param name="forceRedirectionAfterAddingToCart">Whether to force redirection after adding to cart</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the product price model
    /// </returns>
    protected virtual async Task<ProductPriceModel> PrepareMasterProductPriceModelAsync(Product product, bool addPriceRangeFrom = false, bool forceRedirectionAfterAddingToCart = false)
    {
        ArgumentNullException.ThrowIfNull(product);

        var currentCurrency = await _workContext.GetWorkingCurrencyAsync();

        var model = new ProductPriceModel
        {
            ProductId = product.Id,
            //add to cart button (ignore "DisableBuyButton" property for grouped products)
            DisableBuyButton = (product.ProductType != ProductType.GroupedProduct && product.DisableBuyButton) ||
                !await _permissionService.AuthorizeAsync(StandardPermission.PublicStore.ENABLE_SHOPPING_CART) ||
                !await _permissionService.AuthorizeAsync(StandardPermission.PublicStore.DISPLAY_PRICES),
            //add to wishlist button (ignore "DisableWishlistButton" property for grouped products)
            DisableWishlistButton = (product.ProductType != ProductType.GroupedProduct && product.DisableWishlistButton) ||
                !await _permissionService.AuthorizeAsync(StandardPermission.PublicStore.ENABLE_WISHLIST) ||
                !await _permissionService.AuthorizeAsync(StandardPermission.PublicStore.DISPLAY_PRICES),
            //compare products
            DisableAddToCompareListButton = !_catalogSettings.CompareProductsEnabled,
            //currency code
            CurrencyCode = currentCurrency.CurrencyCode,
            ForceRedirectionAfterAddingToCart = forceRedirectionAfterAddingToCart
        };

        if (!await _permissionService.AuthorizeAsync(StandardPermission.PublicStore.DISPLAY_PRICES))
        {
            model.OldPrice = null;
            model.OldPriceValue = null;
            model.Price = null;
            model.PriceValue = null;
            model.HidePrices = true;

            return model;
        }

        if (addPriceRangeFrom && product.ProductType == ProductType.GroupedProduct)
        {
            await PrepareGroupedProductPriceModelAsync(product, model);

            return model;
        }

        //pre-order
        if (product.AvailableForPreOrder)
        {
            model.AvailableForPreOrder = !product.PreOrderAvailabilityStartDateTimeUtc.HasValue ||
                product.PreOrderAvailabilityStartDateTimeUtc.Value >=
                DateTime.UtcNow;

            model.PreOrderAvailabilityStartDateTimeUtc = product.PreOrderAvailabilityStartDateTimeUtc;
        }

        if (product.CustomerEntersPrice)
        {
            model.CustomerEntersPrice = true;

            return model;
        }

        if (product.CallForPrice &&
            //also check whether the current user is impersonated
            (!_orderSettings.AllowAdminsToBuyCallForPriceProducts ||
                _workContext.OriginalCustomerIfImpersonated == null))
        {
            model.CallForPrice = true;

            //call for price
            model.OldPrice = null;
            model.OldPriceValue = null;
            model.Price = await _localizationService.GetResourceAsync("Products.CallForPrice");
            model.PriceValue = null;

            return model;
        }

        var store = await _storeContext.GetCurrentStoreAsync();
        var customer = await _workContext.GetCurrentCustomerAsync();

        //prices
        decimal minPossiblePriceWithoutDiscount;
        decimal minPossiblePriceWithDiscount;
        var hasMultiplePrices = false;

        if (addPriceRangeFrom)
            (hasMultiplePrices, minPossiblePriceWithoutDiscount, minPossiblePriceWithDiscount) = await GetFromPriceAsync(product, customer, store);
        else
            (minPossiblePriceWithoutDiscount, minPossiblePriceWithDiscount, _, _) = await _priceCalculationService.GetFinalPriceAsync(product, customer, store);

        var (oldPriceBase, _) = await _taxService.GetProductPriceAsync(product, product.OldPrice);
        var (finalPriceWithoutDiscountBase, _) = await _taxService.GetProductPriceAsync(product, minPossiblePriceWithoutDiscount);
        var (finalPriceWithDiscountBase, _) = await _taxService.GetProductPriceAsync(product, minPossiblePriceWithDiscount);
        var oldPrice = await _currencyService.ConvertFromPrimaryStoreCurrencyAsync(oldPriceBase, currentCurrency);
        var finalPriceWithoutDiscount = await _currencyService.ConvertFromPrimaryStoreCurrencyAsync(finalPriceWithoutDiscountBase, currentCurrency);
        var finalPriceWithDiscount = await _currencyService.ConvertFromPrimaryStoreCurrencyAsync(finalPriceWithDiscountBase, currentCurrency);

        model.Price = await _priceFormatter.FormatPriceAsync(finalPriceWithoutDiscount);
        if (finalPriceWithoutDiscountBase != oldPriceBase && oldPriceBase > decimal.Zero)
        {
            model.OldPrice = await _priceFormatter.FormatPriceAsync(oldPrice);
            model.OldPriceValue = oldPrice;
        }
        else
        {
            model.OldPrice = null;
            model.OldPriceValue = null;
        }

        if (addPriceRangeFrom)
        {
            var strikeThroughPrice = decimal.Zero;

            if (finalPriceWithoutDiscountBase != finalPriceWithDiscountBase)
                strikeThroughPrice = finalPriceWithoutDiscount;

            if (strikeThroughPrice > decimal.Zero)
            {
                model.OldPrice = await _priceFormatter.FormatPriceAsync(strikeThroughPrice);
                model.OldPriceValue = strikeThroughPrice;
            }

            model.Price = await _priceFormatter.FormatPriceAsync(finalPriceWithDiscount);
        }

        if (finalPriceWithoutDiscountBase != finalPriceWithDiscountBase)
        {
            model.PriceWithDiscount = await _priceFormatter.FormatPriceAsync(finalPriceWithDiscount);
            model.PriceWithDiscountValue = finalPriceWithDiscount;
        }

        model.PriceValue = finalPriceWithDiscount;

        if (hasMultiplePrices)
            model.Price = string.Format(await _localizationService.GetResourceAsync("Products.PriceRangeFrom"), model.Price);

        //property for German market
        //we display tax/shipping info only with "shipping enabled" for this product
        //we also ensure this it's not free shipping
        model.DisplayTaxShippingInfo = _catalogSettings.DisplayTaxShippingInfoProductBoxes
            && product.IsShipEnabled
            && !product.IsFreeShipping;

        if (product.IsRental)
        {
            model.IsRental = true;
            model.OldPrice = await _priceFormatter.FormatRentalProductPeriodAsync(product, model.OldPrice);
            model.Price = await _priceFormatter.FormatRentalProductPeriodAsync(product, model.Price);
            var priceStr = await _priceFormatter.FormatPriceAsync(finalPriceWithDiscount);
            model.RentalPrice = await _priceFormatter.FormatRentalProductPeriodAsync(product, priceStr);
            model.RentalPriceValue = finalPriceWithDiscount;
        }

        //PAngV default base price (used in Germany)
        model.BasePricePAngV = await _priceFormatter.FormatBasePriceAsync(product, finalPriceWithDiscountBase);
        model.BasePricePAngVValue = finalPriceWithDiscountBase;

        return model;
    }

    /// <summary>
    /// Prepare the product overview picture model
    /// </summary>
    /// <param name="product">Product</param>
    /// <param name="productThumbPictureSize">Product thumb picture size (longest side); pass null to use the default value of media settings</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains picture models
    /// </returns>
    protected virtual async Task<IList<PictureModel>> PrepareMasterProductOverviewPicturesModelAsync(Product product, int? productThumbPictureSize = null)
    {
        ArgumentNullException.ThrowIfNull(product);

        var productName = await _localizationService.GetLocalizedAsync(product, x => x.Name);
        //If a size has been set in the view, we use it in priority
        var pictureSize = productThumbPictureSize ?? _mediaSettings.ProductThumbPictureSize;

        //prepare picture model
        var cacheKey = _staticCacheManager.PrepareKeyForDefaultCache(NopModelCacheDefaults.ProductOverviewPicturesModelKey,
            product, pictureSize, true, _catalogSettings.DisplayAllPicturesOnCatalogPages, await _workContext.GetWorkingLanguageAsync(),
            _webHelper.IsCurrentConnectionSecured(), await _storeContext.GetCurrentStoreAsync());

        var cachedPictures = await _staticCacheManager.GetAsync(cacheKey, async () =>
        {
            async Task<PictureModel> preparePictureModelAsync(Picture picture)
            {
                //we have to keep the url generation order "full size -> preview" because picture can be updated twice
                //this section of code requires detailed analysis in the future
                (var fullSizeImageUrl, picture) = await _pictureService.GetPictureUrlAsync(picture);
                (var imageUrl, picture) = await _pictureService.GetPictureUrlAsync(picture, pictureSize);

                return new PictureModel
                {
                    ImageUrl = imageUrl,
                    FullSizeImageUrl = fullSizeImageUrl,
                    //"title" attribute
                    Title = (picture != null && !string.IsNullOrEmpty(picture.TitleAttribute))
                        ? picture.TitleAttribute
                        : string.Format(await _localizationService.GetResourceAsync("Media.Product.ImageLinkTitleFormat"),
                            productName),
                    //"alt" attribute
                    AlternateText = (picture != null && !string.IsNullOrEmpty(picture.AltAttribute))
                        ? picture.AltAttribute
                        : string.Format(await _localizationService.GetResourceAsync("Media.Product.ImageAlternateTextFormat"),
                            productName)
                };
            }

            //all pictures
            var pictures = (await _pictureService
                    .GetPicturesByProductIdAsync(product.Id, _catalogSettings.DisplayAllPicturesOnCatalogPages ? 0 : 1))
                .DefaultIfEmpty(null);
            var pictureModels = await pictures
                .SelectAwait(async picture => await preparePictureModelAsync(picture))
                .ToListAsync();
            return pictureModels;
        });

        return cachedPictures;
    }

    /// <summary>
    /// Prepare the product specification model
    /// </summary>
    /// <param name="product">Product</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the product specification model
    /// </returns>
    public virtual async Task<ProductSpecificationModel> PrepareMasterProductSpecificationModelAsync(Product product)
    {
        ArgumentNullException.ThrowIfNull(product);

        var model = new ProductSpecificationModel();

        // Add non-grouped attributes first
        model.Groups.Add(new ProductSpecificationAttributeGroupModel
        {
            Attributes = await PrepareProductSpecificationAttributeModelAsync(product, null)
        });

        // Add grouped attributes
        var groups = await _specificationAttributeService.GetProductSpecificationAttributeGroupsAsync(product.Id);
        foreach (var group in groups)
        {
            model.Groups.Add(new ProductSpecificationAttributeGroupModel
            {
                Id = group.Id,
                Name = await _localizationService.GetLocalizedAsync(group, x => x.Name),
                Attributes = await PrepareProductSpecificationAttributeModelAsync(product, group)
            });
        }

        return model;
    }

    /// <summary>
    /// Prepare the product review overview model
    /// </summary>
    /// <param name="product">Product</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the product review overview model
    /// </returns>
    protected virtual async Task<ProductReviewOverviewModel> PrepareMasterProductReviewOverviewModelAsync(Product product)
    {
        ProductReviewOverviewModel productReview;
        var currentStore = await _storeContext.GetCurrentStoreAsync();

        if (_catalogSettings.ShowProductReviewsPerStore)
        {
            var cacheKey = _staticCacheManager.PrepareKeyForDefaultCache(NopModelCacheDefaults.ProductReviewsModelKey, product, currentStore);

            productReview = await _staticCacheManager.GetAsync(cacheKey, async () =>
            {
                var productReviews = await _productReviewService.GetAllProductReviewsAsync(productId: product.Id, approved: true, storeId: currentStore.Id);

                return new ProductReviewOverviewModel
                {
                    RatingSum = productReviews.Sum(pr => pr.Rating),
                    TotalReviews = productReviews.Count
                };
            });
        }
        else
        {
            productReview = new ProductReviewOverviewModel
            {
                RatingSum = product.ApprovedRatingSum,
                TotalReviews = product.ApprovedTotalReviews
            };
        }

        if (productReview != null)
        {
            productReview.ProductId = product.Id;
            productReview.AllowCustomerReviews = product.AllowCustomerReviews;
            productReview.CanCurrentCustomerLeaveReview = _catalogSettings.AllowAnonymousUsersToReviewProduct || !await _customerService.IsGuestAsync(await _workContext.GetCurrentCustomerAsync());
            productReview.CanAddNewReview = await _productReviewService.CanAddReviewAsync(product.Id, _catalogSettings.ShowProductReviewsPerStore ? currentStore.Id : 0);
        }

        return productReview;
    }

    /// <summary>
    /// Prepare the product to wishlist model
    /// </summary>
    /// <param name="product">Product</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the product add to wishlist model
    /// </returns>
    protected virtual async Task<ProductToWishlistModel> PrepareMasterProductToWishlistModelAsync(Product product)
    {
        ArgumentNullException.ThrowIfNull(product);

        var model = new ProductToWishlistModel
        {
            ProductId = product.Id
        };
        //custom wishlists
        var currentCustomer = await _workContext.GetCurrentCustomerAsync();
        var currentWishlists = await _customWishlistService.GetAllCustomWishlistsAsync(currentCustomer.Id);
        foreach (var wishlist in currentWishlists)
        {
            var customWishlistModel = new CustomWishlistModel
            {
                Id = wishlist.Id,
                Name = wishlist.Name
            };
            model.CustomWishlistItems.Add(customWishlistModel);
        }
        return model;
    }

    /// <summary>
    /// Prepare the grouped product overview price model
    /// </summary>
    /// <param name="product">Product</param>
    /// <param name="priceModel">Price model</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    protected virtual async Task PrepareGroupedProductPriceModelAsync(Product product, ProductPriceModel priceModel)
    {
        var store = await _storeContext.GetCurrentStoreAsync();
        var associatedProducts = await _productService.GetAssociatedProductsAsync(product.Id,
            store.Id);

        if (!associatedProducts.Any())
            return;

        //we have at least one associated product
        //find a minimum possible price
        decimal? minPossiblePrice = null;
        Product minPriceProduct = null;
        var customer = await _workContext.GetCurrentCustomerAsync();
        foreach (var associatedProduct in associatedProducts)
        {
            var (_, tmpMinPossiblePrice, _, _) = await _priceCalculationService.GetFinalPriceAsync(associatedProduct, customer, store);

            //calculate price for the maximum quantity if we have tier prices, and choose minimal
            tmpMinPossiblePrice = Math.Min(tmpMinPossiblePrice,
                (await _priceCalculationService.GetFinalPriceAsync(associatedProduct, customer, store, quantity: int.MaxValue)).finalPrice);

            if (minPossiblePrice.HasValue && tmpMinPossiblePrice >= minPossiblePrice.Value)
                continue;

            minPriceProduct = associatedProduct;
            minPossiblePrice = tmpMinPossiblePrice;
        }

        if (minPriceProduct == null || minPriceProduct.CustomerEntersPrice)
            return;

        if (minPriceProduct.CallForPrice &&
            //also check whether the current user is impersonated
            (!_orderSettings.AllowAdminsToBuyCallForPriceProducts ||
             _workContext.OriginalCustomerIfImpersonated == null))
        {
            priceModel.OldPrice = null;
            priceModel.OldPriceValue = null;
            priceModel.Price = await _localizationService.GetResourceAsync("Products.CallForPrice");
            priceModel.PriceValue = null;
        }
        else
        {
            //calculate prices
            var (finalPriceBase, _) = await _taxService.GetProductPriceAsync(minPriceProduct, minPossiblePrice.Value);
            var finalPrice = await _currencyService.ConvertFromPrimaryStoreCurrencyAsync(finalPriceBase, await _workContext.GetWorkingCurrencyAsync());

            priceModel.OldPrice = null;
            priceModel.OldPriceValue = null;
            priceModel.Price = string.Format(await _localizationService.GetResourceAsync("Products.PriceRangeFrom"), await _priceFormatter.FormatPriceAsync(finalPrice));
            priceModel.PriceValue = finalPrice;

            //PAngV default baseprice (used in Germany)
            priceModel.BasePricePAngV = await _priceFormatter.FormatBasePriceAsync(product, finalPriceBase);
            priceModel.BasePricePAngVValue = finalPriceBase;
        }
    }

    /// <summary>
    /// Gets the minimum possible product price
    /// </summary>
    /// <param name="product">Product</param>
    /// <param name="customer">Customer</param>
    /// <param name="store">Store</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the minimum possible product price
    /// </returns>
    protected virtual async Task<(bool hasMultiplePrices, decimal minPossiblePriceWithoutDiscount, decimal minPossiblePriceWithDiscount)> GetFromPriceAsync(Product product, Customer customer, Store store)
    {
        var hasMultiplePrices = false;

        //calculate the base product price
        var (minPossiblePriceWithoutDiscount, minPossiblePriceWithDiscount, _, _) = await _priceCalculationService
            .GetFinalPriceAsync(product, customer, store);

        //calculate price based on price adjustments of combinations and attributes
        if (_catalogSettings.DisplayFromPrices)
        {
            //prepare cache key
            var customerRoleIds = await _customerService.GetCustomerRoleIdsAsync(customer);
            var cacheKey = _staticCacheManager
                .PrepareKeyForDefaultCache(NopCatalogDefaults.ProductMultiplePriceCacheKey, product, customerRoleIds, store);
            if (!_catalogSettings.CacheProductPrices || product.IsRental)
                cacheKey.CacheTime = 0;

            //try to cache the min price
            var cachedPrice = await _staticCacheManager.GetAsync(cacheKey, async () =>
            {
                var prices = new List<(decimal PriceWithoutDiscount, decimal PriceWithDiscount)>();

                //we shouldn't use the base product price if there is at least one required attribute
                var ignoreBasePrice = (await _productAttributeService.GetProductAttributeMappingsByProductIdAsync(product.Id))
                    .Any(am => !am.IsNonCombinable() && am.IsRequired);

                //check all possible attribute combinations for min price
                var allAttributesXml = await _productAttributeParser.GenerateAllCombinationsAsync(product, true);
                foreach (var attributesXml in allAttributesXml)
                {
                    var warnings = await _shoppingCartService
                        .GetShoppingCartItemAttributeWarningsAsync(customer, ShoppingCartType.ShoppingCart, product, 1, attributesXml, true, true, true);
                    if (warnings.Any())
                        continue;

                    //check for overridden combination price, we should use it instead of the base product price if it exists
                    var combination = await _productAttributeParser.FindProductAttributeCombinationAsync(product, attributesXml);
                    if (combination?.OverriddenPrice.HasValue ?? false)
                    {
                        var (priceWithoutDiscount, priceWithDiscount, _, _) = await _priceCalculationService
                            .GetFinalPriceAsync(product, customer, store, combination.OverriddenPrice.Value, decimal.Zero, true, 1, null, null);
                        prices.Add((priceWithoutDiscount, priceWithDiscount));
                        continue;
                    }

                    //or check for attribute price adjustment, in this case we should add it to the base product price
                    var attributeValues = await _productAttributeParser.ParseProductAttributeValuesAsync(attributesXml);
                    var additionalCharge = await attributeValues.SumAwaitAsync(async attributeValue =>
                        await _priceCalculationService.GetProductAttributeValuePriceAdjustmentAsync(product, attributeValue, customer, store));
                    if (additionalCharge != decimal.Zero)
                    {
                        var (priceWithoutDiscount, priceWithDiscount, _, _) = await _priceCalculationService
                            .GetFinalPriceAsync(product, customer, store, additionalCharge);
                        prices.Add((priceWithoutDiscount, priceWithDiscount));
                        continue;
                    }

                    //there are no price adjustments of combinations and attributes, so add the base product price in the list as possible
                    prices.Add((minPossiblePriceWithoutDiscount, minPossiblePriceWithDiscount));
                }

                //don't cache (return null) if there are no multiple prices
                if (prices.Distinct().Count() < 2)
                    return null;

                //find the min price
                var (minPriceWithoutDiscount, minPriceWithDiscount) = prices.OrderBy(p => p.PriceWithDiscount).First();
                return new { PriceWithoutDiscount = minPriceWithoutDiscount, PriceWithDiscount = minPriceWithDiscount, IgnoreBasePrice = ignoreBasePrice };
            });

            if (cachedPrice is not null)
            {
                hasMultiplePrices = true;

                //change min product price
                if (cachedPrice.IgnoreBasePrice || cachedPrice.PriceWithDiscount < minPossiblePriceWithDiscount)
                {
                    minPossiblePriceWithoutDiscount = cachedPrice.PriceWithoutDiscount;
                    minPossiblePriceWithDiscount = cachedPrice.PriceWithDiscount;
                }
            }
        }

        //calculate price for the maximum quantity (in case if we have tier prices)
        //when there is just one tier price (with  qty 1), there are no actual savings in the list.
        var tierPrices = await _productService.GetTierPricesAsync(product, customer, store);
        if (tierPrices.Any() && (tierPrices.Count > 1 || tierPrices[0].Quantity > 1))
        {
            hasMultiplePrices = true;

            var (minTierPriceWithoutDiscount, minTierPriceWithDiscount, _, _) = await _priceCalculationService
                .GetFinalPriceAsync(product, customer, store, quantity: int.MaxValue);
            if (minTierPriceWithDiscount < minPossiblePriceWithDiscount)
            {
                //change min product price
                minPossiblePriceWithoutDiscount = minTierPriceWithoutDiscount;
                minPossiblePriceWithDiscount = minTierPriceWithDiscount;
            }
        }

        return (hasMultiplePrices, minPossiblePriceWithoutDiscount, minPossiblePriceWithDiscount);
    }

    /// <summary>
    /// Prepare the product specification models
    /// </summary>
    /// <param name="product">Product</param>
    /// <param name="group">Specification attribute group</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the list of product specification model
    /// </returns>
    protected virtual async Task<IList<ProductSpecificationAttributeModel>> PrepareProductSpecificationAttributeModelAsync(Product product, SpecificationAttributeGroup group)
    {
        ArgumentNullException.ThrowIfNull(product);

        var productSpecificationAttributes = await _specificationAttributeService.GetProductSpecificationAttributesAsync(
            product.Id, specificationAttributeGroupId: group?.Id, showOnProductPage: true);

        var result = new List<ProductSpecificationAttributeModel>();

        foreach (var psa in productSpecificationAttributes)
        {
            var option = await _specificationAttributeService.GetSpecificationAttributeOptionByIdAsync(psa.SpecificationAttributeOptionId);

            var model = result.FirstOrDefault(model => model.Id == option.SpecificationAttributeId);
            if (model == null)
            {
                var attribute = await _specificationAttributeService.GetSpecificationAttributeByIdAsync(option.SpecificationAttributeId);
                model = new ProductSpecificationAttributeModel
                {
                    Id = attribute.Id,
                    Name = await _localizationService.GetLocalizedAsync(attribute, x => x.Name)
                };
                result.Add(model);
            }

            var value = new ProductSpecificationAttributeValueModel
            {
                AttributeTypeId = psa.AttributeTypeId,
                ColorSquaresRgb = option.ColorSquaresRgb,
                ValueRaw = psa.AttributeType switch
                {
                    SpecificationAttributeType.Option => WebUtility.HtmlEncode(await _localizationService.GetLocalizedAsync(option, x => x.Name)),
                    SpecificationAttributeType.CustomText => WebUtility.HtmlEncode(await _localizationService.GetLocalizedAsync(psa, x => x.CustomValue)),
                    SpecificationAttributeType.CustomHtmlText => await _localizationService.GetLocalizedAsync(psa, x => x.CustomValue),
                    SpecificationAttributeType.Hyperlink => $"<a href='{psa.CustomValue}' target='_blank'>{psa.CustomValue}</a>",
                    _ => null
                }
            };

            model.Values.Add(value);
        }

        return result;
    }

}
