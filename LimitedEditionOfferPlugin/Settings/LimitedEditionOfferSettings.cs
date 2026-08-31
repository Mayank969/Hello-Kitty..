using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nop.Core.Configuration;

namespace Nop.Plugin.LimitedEditionOfferPlugin.Settings;

public class LimitedEditionOfferSettings : ISettings
{
    public int NumberOfProducts { get; set; } = 10;

    public int ProductsPerView { get; set; } = 4;

    public bool AutoSlide { get; set; } = true;

    public int SlideInterval { get; set; } = 3000;

    public bool ShowStockStatus { get; set; } = true;

    public bool ShowDiscountPercentage { get; set; } = true;
}
