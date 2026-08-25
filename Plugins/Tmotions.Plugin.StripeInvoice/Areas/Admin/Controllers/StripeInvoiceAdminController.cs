using Microsoft.AspNetCore.Mvc;
using Nop.Services.Configuration;
using Nop.Web.Framework.Controllers;
using Tmotions.Plugin.Payments.StripeInvoice.Areas.Admin.Models;
using Tmotions.Plugin.Payments.StripeInvoice.Models;

namespace Tmotions.Plugin.Payments.StripeInvoice.Areas.Admin.Controllers;

[Area("Admin")]
public class StripeInvoiceAdminController : BasePluginController
{
    private readonly ISettingService _settingService;

    public StripeInvoiceAdminController(ISettingService settingService)
    {
        _settingService = settingService;
    }

    [HttpGet]
    public async Task<IActionResult> Configure()
    {
        var settings = await _settingService.LoadSettingAsync<StripeInvoiceSettings>();

        var model = new ConfigurationModel
        {
            SecretKey = settings.SecretKey,
            PublishableKey = settings.PublishableKey,
            DaysUntilDue = settings.DaysUntilDue,
            WebHookSecret = settings.WebhookSecret
        };

        return View("~/Plugins/Tmotions.Plugin.StripeInvoice/Areas/Admin/Views/Configure.cshtml", model);
    }

    [HttpPost]
    public async Task<IActionResult> Configure(ConfigurationModel model)
    {
        var settings = await _settingService.LoadSettingAsync<StripeInvoiceSettings>();
        settings.SecretKey = model.SecretKey;
        settings.PublishableKey = model.PublishableKey;
        settings.DaysUntilDue = model.DaysUntilDue;
        settings.WebhookSecret = model.WebHookSecret;
        await _settingService.SaveSettingAsync(settings);
        return RedirectToAction(nameof(Configure));
    }
}