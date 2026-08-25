using LimitedEditionOfferPlugin.Factories;
using Microsoft.AspNetCore.Mvc;
using Nop.Web.Framework.Components;

namespace LimitedEditionOfferPlugin.Components;

public class LimitedEditionOfferViewComponent : NopViewComponent
{
    #region Utilities
    protected readonly ILimitedEditionOfferFactory _limitedEditionOfferFactory;
    #endregion

    #region ctor
    public LimitedEditionOfferViewComponent(ILimitedEditionOfferFactory limitedEditionOfferFactory)
    {
        _limitedEditionOfferFactory = limitedEditionOfferFactory;
    }
    #endregion

    /// <summary>
    /// InvokeAsync
    /// </summary>
    /// <returns></returns>
    public async Task<IViewComponentResult> InvokeAsync()
    {
        var model = await _limitedEditionOfferFactory.PrepareLimitedEditionOfferModelAsync(0);

        if (!model.Products.Any())
            return Content("");

        return View("~/Plugins/Misc.LimitedEditionOffer/Views/Shared/Components/LimitedEditionOffer/Default.cshtml", model);
    }
}

