using Nop.Core.Domain.Catalog;
using Nop.Web.Areas.Admin.Models.Catalog;

namespace Nop.Web.Custom1.Areas.Admin.Factories;

/// <summary>
/// Represents the product review model factory
/// </summary>
public partial interface IMasterProductReviewModelFactory
{
    #region ProductReview

    /// <summary>
    /// Prepare Master product review search model
    /// </summary>
    /// <param name="searchModel">Master Product review search model</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the Master product review search model
    /// </returns>
    Task<ProductReviewSearchModel> PrepareMasterProductReviewSearchModelAsync(ProductReviewSearchModel searchModel);

    /// <summary>
    /// Prepare paged Master product review list model
    /// </summary>
    /// <param name="searchModel">Master Product review search model</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the Master product review list model
    /// </returns>
    Task<ProductReviewListModel> PrepareMasterProductReviewListModelAsync(ProductReviewSearchModel searchModel);

    /// <summary>
    /// Prepare Master product review model
    /// </summary>
    /// <param name="model">Master Product review model</param>
    /// <param name="productReview">Master Product review</param>
    /// <param name="excludeProperties">Whether to exclude populating of some properties of model</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the Master product review model
    /// </returns>
    Task<ProductReviewModel> PrepareMasterProductReviewModelAsync(ProductReviewModel model, ProductReview productReview, bool excludeProperties = false);

    #endregion

    #region MasterProductReviewReveiwTypeMapping

    /// <summary>
    /// Prepare paged product reviews mapping list model
    /// </summary>
    /// <param name="searchModel">Product review and review type mapping search model</param>
    /// <param name="productReview">Master Product review</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the Master product review and review type mapping list model
    /// </returns>
    Task<ProductReviewReviewTypeMappingListModel> PrepareMasterProductReviewReviewTypeMappingListModelAsync(ProductReviewReviewTypeMappingSearchModel searchModel,
        ProductReview productReview);

    #endregion
}