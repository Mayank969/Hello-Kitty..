using Nop.Web.Framework.Models;
using Nop.Web.Framework.Mvc.ModelBinding;

namespace Tmotions.Plugin.Payments.StripeInvoice.Areas.Admin.Models;

public record ConfigurationModel : BaseNopModel
{
    [NopResourceDisplayName("Plugins.Payments.StripeInvoice.Fields.SecretKey")]
    public string SecretKey { get; set; }

    [NopResourceDisplayName("Plugins.Payments.StripeInvoice.Fields.PublishableKey")]
    public string PublishableKey { get; set; }

    [NopResourceDisplayName("Plugins.Payments.StripeInvoice.Fields.DaysUntilDue")]
    public int DaysUntilDue { get; set; }

    [NopResourceDisplayName("Plugins.Payments.StripeInvoice.Fields.WebHookSecret")]
    public string WebHookSecret { get; set; }
}
