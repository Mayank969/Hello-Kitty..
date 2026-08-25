namespace Nop.Plugin.LimitedEditionOfferPlugin.Models;

public class LimitedEditionOfferSettingsModel
{

    public int NumberOfProducts { get; set; }

    public int ProductsPerView { get; set; }

    public bool AutoSlide { get; set; }

    public int SlideInterval { get; set; }

    public bool ShowStockStatus { get; set; }

    public bool ShowDiscountPercentage { get; set; }

}
