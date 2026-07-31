using Nop.Core.Domain.Catalog;
using Nop.Web.Areas.Admin.Models.Catalog;
using StockQuantityHistoryListModel = Nop.Web.Areas.Admin.Models.Catalog.StockQuantityHistoryListModel;

namespace Nop.Web.Custom1.Areas.Admin.Factories;

public partial interface IMasterProductModelFactory
{

    /// <summary>
    /// Prepare  master product search model
    /// </summary>
    /// <param name="searchModel"> Product search model</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the  master product search model
    /// </returns>
    Task<ProductSearchModel> PrepareProductSearchModelAsync(ProductSearchModel searchModel);

    /// <summary>
    /// Prepare paged  master product list model
    /// </summary>
    /// <param name="searchModel"> Master Product search model</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the  master product list model
    /// </returns>
    Task<ProductListModel> PrepareProductListModelAsync(ProductSearchModel searchModel);

    /// <summary>
    /// Prepare  master product model
    /// </summary>
    /// <param name="model"> Product model</param>
    /// <param name=" master product"> Master Product</param>
    /// <param name="excludeProperties">Whether to exclude populating of some properties of model</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the  master product model
    /// </returns>
    Task<ProductModel> PrepareProductModelAsync(ProductModel model, Product product, bool excludeProperties = false);

    /// <summary>
    /// Prepare required  master product search model to add to the  master product
    /// </summary>
    /// <param name="searchModel">Required  master product search model to add to the  master product</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the required  master product search model to add to the  master product
    /// </returns>
    Task<AddRequiredProductSearchModel> PrepareAddRequiredProductSearchModelAsync(AddRequiredProductSearchModel searchModel);

    /// <summary>
    /// Prepare required  master product list model to add to the  master product
    /// </summary>
    /// <param name="searchModel">Required  master product search model to add to the  master product</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the required  master product list model to add to the  master product
    /// </returns>
    Task<AddRequiredProductListModel> PrepareAddRequiredProductListModelAsync(AddRequiredProductSearchModel searchModel);

    /// <summary>
    /// Prepare paged related  master product list model
    /// </summary>
    /// <param name="searchModel">Related  master product search model</param>
    /// <param name="product"> Product</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the related  master product list model
    /// </returns>
    Task<RelatedProductListModel> PrepareRelatedProductListModelAsync(RelatedProductSearchModel searchModel, Product product);

    /// <summary>
    /// Prepare related  master product search model to add to the  master product
    /// </summary>
    /// <param name="searchModel">Related  master product search model to add to the  master product</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the related  master product search model to add to the  master product
    /// </returns>
    Task<AddRelatedProductSearchModel> PrepareAddRelatedProductSearchModelAsync(AddRelatedProductSearchModel searchModel);

    /// <summary>
    /// Prepare paged related  master product list model to add to the  master product
    /// </summary>
    /// <param name="searchModel">Related  master product search model to add to the  master product</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the related  master product list model to add to the  master product
    /// </returns>
    Task<AddRelatedProductListModel> PrepareAddRelatedProductListModelAsync(AddRelatedProductSearchModel searchModel);

    /// <summary>
    /// Prepare paged cross-sell master product list model
    /// </summary>
    /// <param name="searchModel">Cross-sell master product search model</param>
    /// <param name=" product"> Product</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the cross-sell  master product list model
    /// </returns>
    Task<CrossSellProductListModel> PrepareCrossSellProductListModelAsync(CrossSellProductSearchModel searchModel, Product product);

    /// <summary>
    /// Prepare paged filter level value list model
    /// </summary>
    /// <param name="searchModel">Filter level value search model</param>
    /// <param name="product"> Product</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the filter level value list model
    /// </returns>
    Task<FilterLevelValueListModel> PrepareFilterLevelValueListModelAsync(FilterLevelValueSearchModel searchModel, Product product);

    /// <summary>
    /// Prepare cross-sell  master product search model to add to the  master product
    /// </summary>
    /// <param name="searchModel">Cross-sell  master product search model to add to the  master product</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the cross-sell  master product search model to add to the  master product
    /// </returns>
    Task<AddCrossSellProductSearchModel> PrepareAddCrossSellProductSearchModelAsync(AddCrossSellProductSearchModel searchModel);

    /// <summary>
    /// Prepare paged cross-sell  master product list model to add to the  master product
    /// </summary>
    /// <param name="searchModel">Cross-sell  master product search model to add to the  master product</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the cross-sell  master product list model to add to the  master product
    /// </returns>
    Task<AddCrossSellProductListModel> PrepareAddCrossSellProductListModelAsync(AddCrossSellProductSearchModel searchModel);

    /// <summary>
    /// Prepare paged associated  master product list model
    /// </summary>
    /// <param name="searchModel">Associated  master product search model</param>
    /// <param name="product"> Product</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the associated  master product list model
    /// </returns>
    Task<AssociatedProductListModel> PrepareAssociatedProductListModelAsync(AssociatedProductSearchModel searchModel, Product product);

    /// <summary>
    /// Prepare associated  master product search model to add to the  master product
    /// </summary>
    /// <param name="searchModel">Associated  master product search model to add to the  master product</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the associated  master product search model to add to the  master product
    /// </returns>
    Task<AddAssociatedProductSearchModel> PrepareAddAssociatedProductSearchModelAsync(AddAssociatedProductSearchModel searchModel);

    /// <summary>
    /// Prepare paged associated  master product list model to add to the  master product
    /// </summary>
    /// <param name="searchModel">Associated  master product search model to add to the  master product</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the associated  master product list model to add to the  master product
    /// </returns>
    Task<AddAssociatedProductListModel> PrepareAddAssociatedProductListModelAsync(AddAssociatedProductSearchModel searchModel);

    /// <summary>
    /// Prepare paged  master product picture list model
    /// </summary>
    /// <param name="searchModel"> Product picture search model</param>
    /// <param name="product"> Product</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the  master product picture list model
    /// </returns>
    Task<ProductPictureListModel> PrepareProductPictureListModelAsync(ProductPictureSearchModel searchModel, Product product);

    /// <summary>
    /// Prepare paged  master product video list model
    /// </summary>
    /// <param name="searchModel"> Product video search model</param>
    /// <param name="product"> Product</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the  master product video list model
    /// </returns>
    Task<ProductVideoListModel> PrepareProductVideoListModelAsync(ProductVideoSearchModel searchModel, Product product);

    /// <summary>
    /// Prepare paged  master product specification attribute list model
    /// </summary>
    /// <param name="searchModel"> Product specification attribute search model</param>
    /// <param name="product"> Product</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the  master product specification attribute list model
    /// </returns>
    Task<ProductSpecificationAttributeListModel> PrepareProductSpecificationAttributeListModelAsync(
        ProductSpecificationAttributeSearchModel searchModel, Product product);

    /// <summary>
    /// Prepare paged  master product specification attribute model
    /// </summary>
    /// <param name="productId"> Product id</param>
    /// <param name="specificationId">Specification attribute id</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the  master product specification attribute model
    /// </returns>
    Task<AddSpecificationAttributeModel> PrepareAddSpecificationAttributeModelAsync(int productId, int? specificationId);

    /// <summary>
    /// Prepare  master product tag search model
    /// </summary>
    /// <param name="searchModel"> Product tag search model</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the  master product tag search model
    /// </returns>
    Task<ProductTagSearchModel> PrepareProductTagSearchModelAsync(ProductTagSearchModel searchModel);

    /// <summary>
    /// Prepare paged  master product tag list model
    /// </summary>
    /// <param name="searchModel"> Product tag search model</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the  master product tag list model
    /// </returns>
    Task<ProductTagListModel> PrepareProductTagListModelAsync(ProductTagSearchModel searchModel);

    /// <summary>
    /// Prepare  master product tag model
    /// </summary>
    /// <param name="model"> Product tag model</param>
    /// <param name="productTag"> Product tag</param>
    /// <param name="excludeProperties">Whether to exclude populating of some properties of model</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the  master product tag model
    /// </returns>
    Task<ProductTagModel> PrepareProductTagModelAsync(ProductTagModel model, ProductTag productTag, bool excludeProperties = false);

    /// <summary>
    /// Prepare tagged  master product list model
    /// </summary>
    /// <param name="searchModel"> Product search model</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains list model for the tagged products
    /// </returns>
    Task<ProductTagProductListModel> PrepareTaggedProductListModelAsync(ProductTagProductSearchModel searchModel);

    /// <summary>
    /// Prepare paged  master product order list model
    /// </summary>
    /// <param name="searchModel"> Product order search model</param>
    /// <param name="product"> Product</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the  master product order list model
    /// </returns>
    Task<ProductOrderListModel> PrepareProductOrderListModelAsync(ProductOrderSearchModel searchModel, Product product);

    /// <summary>
    /// Prepare paged tier price list model
    /// </summary>
    /// <param name="searchModel">Tier price search model</param>
    /// <param name=" master product"> Product</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the tier price list model
    /// </returns>
    Task<TierPriceListModel> PrepareTierPriceListModelAsync(TierPriceSearchModel searchModel, Product product);

    /// <summary>
    /// Prepare tier price model
    /// </summary>
    /// <param name="model">Tier price model</param>
    /// <param name="product"> Product</param>
    /// <param name="tierPrice">Tier price</param>
    /// <param name="excludeProperties">Whether to exclude populating of some properties of model</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the ier price model
    /// </returns>
    Task<TierPriceModel> PrepareTierPriceModelAsync(TierPriceModel model, Product product, TierPrice tierPrice, bool excludeProperties = false);

    /// <summary>
    /// Prepare paged stock quantity history list model
    /// </summary>
    /// <param name=product"> Product</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the stock quantity history list model
    /// </returns>
    Task<StockQuantityHistoryListModel> PrepareStockQuantityHistoryListModelAsync(StockQuantityHistorySearchModel searchModel, Product product);

    /// <summary>
    /// Prepare paged  master product attribute mapping list model
    /// </summary>
    /// <param name="searchModel"> Product attribute mapping search model</param>
    /// <param name="product"> Product</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the  master product attribute mapping list model
    /// </returns>
    Task<ProductAttributeMappingListModel> PrepareProductAttributeMappingListModelAsync(ProductAttributeMappingSearchModel searchModel, Product product);

    /// <summary>
    /// Prepare  master product attribute mapping model
    /// </summary>
    /// <param name="model"> Product attribute mapping model</param>
    /// <param name=" master product"> Product</param>
    /// <param name="productAttributeMapping"> Product attribute mapping</param>
    /// <param name="excludeProperties">Whether to exclude populating of some properties of model</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the  master product attribute mapping model
    /// </returns>
    Task<ProductAttributeMappingModel> PrepareProductAttributeMappingModelAsync(ProductAttributeMappingModel model, Product product, MasterProductAttributeMapping productAttributeMapping, bool excludeProperties = false);

    /// <summary>
    /// Prepare paged  master product attribute value list model
    /// </summary>
    /// <param name="searchModel"> Product attribute value search model</param>
    /// <param name="productAttributeMapping"> Product attribute mapping</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the  master product attribute value list model
    /// </returns>
    Task<ProductAttributeValueListModel> PrepareProductAttributeValueListModelAsync(ProductAttributeValueSearchModel searchModel,
        MasterProductAttributeMapping productAttributeMapping);

    /// <summary>
    /// Prepare  master product attribute value model
    /// </summary>
    /// <param name="model"> Product attribute value model</param>
    /// <param name="productAttributeMapping"> Product attribute mapping</param>
    /// <param name="productAttributeValue"> Product attribute value</param>
    /// <param name="excludeProperties">Whether to exclude populating of some properties of model</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the  master product attribute value model
    /// </returns>
    Task<ProductAttributeValueModel> PrepareProductAttributeValueModelAsync(ProductAttributeValueModel model,
        MasterProductAttributeMapping productAttributeMapping, ProductAttributeValue productAttributeValue, bool excludeProperties = false);

    /// <summary>
    /// Prepare  master product model to associate to the  master product attribute value
    /// </summary>
    /// <param name="searchModel"> Product model to associate to the  master product attribute value</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the  master product model to associate to the  master product attribute value
    /// </returns>
    Task<AssociateProductToAttributeValueSearchModel> PrepareAssociateProductToAttributeValueSearchModelAsync(
        AssociateProductToAttributeValueSearchModel searchModel);

    /// <summary>
    /// Prepare paged  master product model to associate to the  master product attribute value
    /// </summary>
    /// <param name="searchModel"> Product model to associate to the  master product attribute value</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the  master product model to associate to the  master product attribute value
    /// </returns>
    Task<AssociateProductToAttributeValueListModel> PrepareAssociateProductToAttributeValueListModelAsync(
        AssociateProductToAttributeValueSearchModel searchModel);

    /// <summary>
    /// Prepare paged  master product attribute combination list model
    /// </summary>
    /// <param name="searchModel"> Product attribute combination search model</param>
    /// <param name="product"> Product</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the  master product attribute combination list model
    /// </returns>
    Task<ProductAttributeCombinationListModel> PrepareProductAttributeCombinationListModelAsync(ProductAttributeCombinationSearchModel searchModel, Product product);

    /// <summary>
    /// Prepare  master product attribute combination model
    /// </summary>
    /// <param name="model"> Product attribute combination model</param>
    /// <param name="product"> Product</param>
    /// <param name="productAttributeCombination"> Product attribute combination</param>
    /// <param name="excludeProperties">Whether to exclude populating of some properties of model</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the  master product attribute combination model
    /// </returns>
    Task<ProductAttributeCombinationModel> PrepareProductAttributeCombinationModelAsync(ProductAttributeCombinationModel model, Product product, ProductAttributeCombination productAttributeCombination, bool excludeProperties = false);

}
