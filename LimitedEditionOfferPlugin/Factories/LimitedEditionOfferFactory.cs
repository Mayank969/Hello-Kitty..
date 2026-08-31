using LimitedEditionOfferPlugin.Models;
using LimitedEditionOfferPlugin.Services;
using Nop.Plugin.LimitedEditionOfferPlugin.Settings;
using Nop.Services.Catalog;
using Nop.Services.Configuration;
using Nop.Services.Media;
using Nop.Services.Security;
using Nop.Services.Seo;
using Nop.Services.Stores;
using Nop.Web.Custom1.Models;

namespace LimitedEditionOfferPlugin.Factories;

public class LimitedEditionOfferFactory : ILimitedEditionOfferFactory
{
    #region Utilities
    private readonly ILimitedEditionOfferService _limitedEditionOfferService;
    private readonly IPictureService _pictureService;
    private readonly IUrlRecordService _urlRecordService;
    protected readonly IAclService _aclService;
    protected readonly IProductService _productService;
    protected readonly IStoreMappingService _storeMappingService;
    private readonly ISettingService _settingService;
    #endregion

    #region ctor
    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="aclService"></param>
    /// <param name="limitedEditionOfferService"></param>
    /// <param name="pictureService"></param>
    /// <param name="urlRecordService"></param>
    /// <param name="productService"></param>
    /// <param name="storeMappingService"></param>
    public LimitedEditionOfferFactory(IAclService aclService, ILimitedEditionOfferService limitedEditionOfferService, IPictureService pictureService,
        IUrlRecordService urlRecordService, IProductService productService, IStoreMappingService storeMappingService, ISettingService settingService)
    {
        _limitedEditionOfferService = limitedEditionOfferService;
        _pictureService = pictureService;
        _urlRecordService = urlRecordService;
        _aclService = aclService;
        _productService = productService;
        _storeMappingService = storeMappingService;
        _settingService = settingService;
    }
    #endregion

    #region Methods
    /// <summary>
    /// Used to fetch Products based on pageSize and pageIndex
    /// </summary>
    /// <param name="pageIndex"></param>
    /// <param name="pageSize"></param>
    /// <returns></returns>
    public async Task<LimitedEditionOfferModel> PrepareLimitedEditionOfferModelAsync(int pageIndex = 0)
    {
        var settings = await _settingService.LoadSettingAsync<LimitedEditionOfferSettings>();

        var pageSize = settings.NumberOfProducts;

        var products = await _limitedEditionOfferService.GetProductsAsync(pageIndex, pageSize);

        var filteredProducts = new List<LimitedEditionProductData>();

        foreach (var product in products)
        {
            if (!await _aclService.AuthorizeAsync(product.Product))
                continue;

            if (!await _storeMappingService.AuthorizeAsync(product.Product))
                continue;

            if (!_productService.ProductIsAvailable(product.Product))
                continue;

            filteredProducts.Add(product);
        }

        var model = new LimitedEditionOfferModel
        {
            Products = new List<LimitedEditionOfferProductModel>()
        };

        foreach (var product in filteredProducts)
        {
            var picture = (await _pictureService.GetPicturesByProductIdAsync(product.Product.Id, 1)).FirstOrDefault();

            var imageUrl = picture != null ? await _pictureService.GetPictureUrlAsync(picture.Id, 300, true) : string.Empty;

            var originalPrice = product.Product.OldPrice > 0 ? product.Product.OldPrice : product.Product.Price;

            var finalPrice = originalPrice;

            if (product.DiscountPercentage > 0)
            {
                var discount = (originalPrice / 100) * product.DiscountPercentage;
                finalPrice = Math.Round(originalPrice - discount, 2);
            }
            else if (product.DiscountAmount > 0)
            {
                finalPrice = Math.Round(originalPrice - product.DiscountAmount, 2);
            }

            var seName = await _urlRecordService.GetSeNameAsync(product.Product);
            // Stock status
            string stockStatus;
            string stockStatusClass;

            if (product.Product.StockQuantity == 0)
            {
                stockStatus = "Out of Stock";
                stockStatusClass = "out-of-stock";
            }
            else if (product.Product.StockQuantity <= 10)
            {
                stockStatus = "Low Stock";
                stockStatusClass = "low-stock";
            }
            else if (product.Product.StockQuantity <= 100)
            {
                stockStatus = "Limited Stock";
                stockStatusClass = "limited-stock";
            }
            else
            {
                stockStatus = "In Stock";
                stockStatusClass = "in-stock";
            }
            model.Products.Add(new LimitedEditionOfferProductModel
            {
                Id = product.Product.Id,
                Name = product.Product.Name,
                ImageUrl = imageUrl,
                OriginalPrice = originalPrice,
                DiscountedPrice = finalPrice,
                DiscountPercentage = (int)product.DiscountPercentage,
                StockQuantity = product.Product.StockQuantity,
                SeName = seName,
                StockStatus = stockStatus,
                StockStatusClass = stockStatusClass
            });
        }
        return model;
    }
    #endregion
}
