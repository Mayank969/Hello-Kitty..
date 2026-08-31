
using Nop.Core.Domain.Catalog;

namespace LimitedEditionOfferPlugin.Models;

public class LimitedEditionProductData
{
    public Product Product { get; set; }

    public decimal DiscountPercentage { get; set; }

    public decimal DiscountAmount { get; set; }
}
