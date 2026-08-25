namespace Nop.Web.Custom1.Models
{
    public class LimitedEditionOfferModel
    {
        public IList<LimitedEditionOfferProductModel> Products { get; set; } = new List<LimitedEditionOfferProductModel>();
    }

    public class LimitedEditionOfferProductModel
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string SeName { get; set; } = string.Empty;

        public string ImageUrl { get; set; } = string.Empty;

        public decimal OriginalPrice { get; set; }

        public decimal DiscountedPrice { get; set; }

        public int DiscountPercentage { get; set; }

        public int StockQuantity { get; set; }

        public string StockStatus { get; set; } = string.Empty;

        public string StockStatusClass { get; set; } = string.Empty;
    }
}
