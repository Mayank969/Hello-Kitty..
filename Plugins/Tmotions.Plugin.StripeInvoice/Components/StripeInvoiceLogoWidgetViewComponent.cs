using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewComponents;
using Nop.Web.Framework.Components;
using Nop.Web.Framework.Infrastructure;

namespace Tmotions.Plugin.Payments.StripeInvoice.Components;

public class StripeInvoiceLogoWidgetViewComponent : NopViewComponent
{
    public IViewComponentResult Invoke(string widgetZone, object additionalData)
    {
        return new ViewViewComponentResult
        {
            ViewName = "~/Plugins/Tmotions.Plugin.Payments.StripeInvoice/Views/_StripeLogoWidget.cshtml"
        };
    }
}