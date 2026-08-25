using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LimitedEditionOfferPlugin.Factories;
using LimitedEditionOfferPlugin.Services;
using Microsoft.AspNetCore.Mvc;
using Nop.Plugin.LimitedEditionOfferPlugin.Models;
using Nop.Plugin.LimitedEditionOfferPlugin.Settings;
using Nop.Services.Configuration;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Mvc.Filters;

namespace LimitedEditionOfferPlugin.Controller;

public class LimitedEditionOfferController : BasePluginController
{
    #region utilities
    private readonly ILimitedEditionOfferFactory _limitedEditionOfferFactory;
    #endregion

    #region ctor
    public LimitedEditionOfferController(ILimitedEditionOfferFactory limitedEditionOfferFactory,
       ISettingService settingService)
    {
        _limitedEditionOfferFactory = limitedEditionOfferFactory;
    }
    #endregion

    /// <summary>
    /// Gets Products based on pageSize and pageIndex
    /// </summary>
    /// <param name="pageIndex"></param>
    /// <param name="pageSize"></param>
    /// <returns></returns>
    [HttpGet]
    public async Task<IActionResult> GetProducts(int pageIndex = 0)
    {
        var model = await _limitedEditionOfferFactory.PrepareLimitedEditionOfferModelAsync(pageIndex);
        return Ok(model);
    }  

}
