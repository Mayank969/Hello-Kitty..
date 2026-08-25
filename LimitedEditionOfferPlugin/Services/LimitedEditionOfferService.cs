using LimitedEditionOfferPlugin.Models;
using Nop.Core;
using Nop.Core.Domain.Catalog;
using Nop.Core.Domain.Discounts;
using Nop.Data;
using Nop.Services.Catalog;

namespace LimitedEditionOfferPlugin.Services;

public class LimitedEditionOfferService : ILimitedEditionOfferService
{
    #region Utilities
    private readonly IRepository<Product> _productRepository;
    private readonly IRepository<Discount> _discountRepository;
    private readonly IRepository<DiscountProductMapping> _discountProductRepository;
    #endregion

    #region ctor
    public LimitedEditionOfferService(IRepository<Product> productRepository, IRepository<Discount> discountRepository, IRepository<DiscountProductMapping> discountProductRepository)
    {
        _productRepository = productRepository;
        _discountRepository = discountRepository;
        _discountProductRepository = discountProductRepository;
    }
    #endregion


    #region Methods
    /// <summary>
    /// Gets Products based on pageSize and pageIndex
    /// </summary>
    /// <param name="pageIndex"></param>
    /// <param name="pageSize"></param>
    /// <returns></returns>
    public async Task<IPagedList<LimitedEditionProductData>> GetProductsAsync(int pageIndex = 0, int pageSize = int.MaxValue)
    {
        var query = from product in _productRepository.Table
            join discountProduct in _discountProductRepository.Table
                on product.Id equals discountProduct.EntityId
            join discount in _discountRepository.Table
                on discountProduct.DiscountId equals discount.Id
            where product.Published && product.VisibleIndividually
               && discount.IsActive
               && discount.StartDateUtc <= DateTime.UtcNow
               && (discount.EndDateUtc == null ||
                   discount.EndDateUtc >= DateTime.UtcNow)
            select new LimitedEditionProductData
            {
                Product = product,
                DiscountPercentage = discount.DiscountPercentage,
                DiscountAmount = discount.DiscountAmount
            };
        query = query.Distinct();
        return await query.ToPagedListAsync(pageIndex, pageSize);
    }
    #endregion
}