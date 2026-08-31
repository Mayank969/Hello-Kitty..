using LimitedEditionOfferPlugin.Components;
using Nop.Services.Cms;
using Nop.Services.Plugins;
using Nop.Web.Framework.Infrastructure;

namespace LimitedEditionOfferPlugin;

public class LimitedEditionOfferPlugin : BasePlugin, IWidgetPlugin
{
    public bool HideInWidgetList => false;

    public Type GetWidgetViewComponent(string widgetZone)
    {
        return typeof(LimitedEditionOfferViewComponent);
    }

    public Task<IList<string>> GetWidgetZonesAsync()
    {
        IList<string> widgetZones = new List<string>
        {
            PublicWidgetZones.HomepageBeforeNews
        };

        return Task.FromResult(widgetZones);
    }

    public override string GetConfigurationPageUrl()
    {
        return "/Admin/LimitedEditionOfferAdmin/Configure";
    }

}