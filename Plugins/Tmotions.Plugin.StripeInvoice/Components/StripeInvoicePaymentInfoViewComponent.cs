using Microsoft.AspNetCore.Mvc;
using Nop.Web.Framework.Components;

namespace Tmotions.Plugin.Payments.StripeInvoice.Components;

public class StripeInvoicePaymentInfoViewComponent : NopViewComponent
{
    public IViewComponentResult Invoke()
    {
        return View("~/Plugins/Tmotions.Plugin.Payments.StripeInvoice/Views/PaymentInfo/Default.cshtml");
    }

}
