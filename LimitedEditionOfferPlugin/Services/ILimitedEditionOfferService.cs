using LimitedEditionOfferPlugin.Models;
using Nop.Core;
using Nop.Core.Domain.Catalog;

namespace LimitedEditionOfferPlugin.Services;

public interface ILimitedEditionOfferService
{
    /// <summary>
    /// Gets Products on pageSize and pageIndex
    /// </summary>
    /// <param name="pageIndex"></param>
    /// <param name="pageSize"></param>
    /// <returns></returns>
    Task<IPagedList<LimitedEditionProductData>> GetProductsAsync(int pageIndex = 0, int pageSize = int.MaxValue);
}
