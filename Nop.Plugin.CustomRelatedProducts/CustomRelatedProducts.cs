using Nop.Plugin.CustomRelatedProducts.Components;
using Nop.Services.Cms;
using Nop.Services.Plugins;
using Nop.Web.Framework.Infrastructure;

namespace CustomRelatedProducts;

public class CustomRelatedProducts : BasePlugin, IWidgetPlugin
{
    public bool HideInWidgetList => false;

    public Type GetWidgetViewComponent(string widgetZone)
    {
        return typeof(CustomRelatedProductsViewComponent);
    }

    public Task<IList<string>> GetWidgetZonesAsync()
    {
        IList<string> widgetZones = new List<string>
        {
            PublicWidgetZones.OrderSummaryCartFooter
        };

        return Task.FromResult(widgetZones);
    }

    public override string GetConfigurationPageUrl()
    {
        return "/Admin/CustomRelatedProductsAdmin/Configure";
    }

}