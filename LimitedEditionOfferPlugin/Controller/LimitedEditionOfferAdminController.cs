using Microsoft.AspNetCore.Mvc;
using Nop.Plugin.LimitedEditionOfferPlugin.Models;
using Nop.Plugin.LimitedEditionOfferPlugin.Settings;
using Nop.Services.Configuration;
using Nop.Web.Framework;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Mvc.Filters;

namespace Nop.Plugin.LimitedEditionOfferPlugin.Controller;

[Area(AreaNames.ADMIN)]
[AuthorizeAdmin]
public class LimitedEditionOfferAdminController : BasePluginController
{
    private readonly ISettingService _settingService;

    public LimitedEditionOfferAdminController(ISettingService settingService)
    {
        _settingService = settingService;
    }

    [HttpGet]
    public async Task<IActionResult> Configure()
    {
        var settings = await _settingService.LoadSettingAsync<LimitedEditionOfferSettings>();

        var model = new LimitedEditionOfferSettingsModel
        {
            NumberOfProducts = settings.NumberOfProducts,
            ProductsPerView = settings.ProductsPerView,
            AutoSlide = settings.AutoSlide,
            SlideInterval = settings.SlideInterval,
            ShowStockStatus = settings.ShowStockStatus,
            ShowDiscountPercentage = settings.ShowDiscountPercentage
        };

        return View("~/Plugins/Misc.LimitedEditionOffer/Views/Configure.cshtml", model);
    }

    [HttpPost]
    public async Task<IActionResult> Configure(LimitedEditionOfferSettingsModel model)
    {
        if (!ModelState.IsValid)
            return View(
                "~/Plugins/Misc.LimitedEditionOffer/Views/Configure.cshtml",
                model);

        var settings = new LimitedEditionOfferSettings
        {
            NumberOfProducts = model.NumberOfProducts,
            ProductsPerView = model.ProductsPerView,
            AutoSlide = model.AutoSlide,
            SlideInterval = model.SlideInterval,
            ShowStockStatus = model.ShowStockStatus,
            ShowDiscountPercentage = model.ShowDiscountPercentage
        };

        await _settingService.SaveSettingAsync(settings);

        return RedirectToAction(nameof(Configure));
    }
}
