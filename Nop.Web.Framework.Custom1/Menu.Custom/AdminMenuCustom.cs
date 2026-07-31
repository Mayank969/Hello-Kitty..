using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.Routing;
using Nop.Core;
using Nop.Core.Domain.FilterLevels;
using Nop.Core.Events;
using Nop.Services.Localization;
using Nop.Services.Plugins;
using Nop.Services.Security;
using Nop.Web.Framework.Menu;

namespace Nop.Web.Framework.Custom.Menu.Custom;

public class AdminMenuCustom : AdminMenu
{
    #region ctor
    public AdminMenuCustom(FilterLevelSettings filterLevelSettings, IActionContextAccessor actionContextAccessor, IEventPublisher eventPublisher, ILocalizationService localizationService, IPermissionService permissionService, IPluginManager<IAdminMenuPlugin> adminMenuPluginManager, IUrlHelperFactory urlHelperFactory, IWorkContext workContext) : base(filterLevelSettings, actionContextAccessor, eventPublisher, localizationService, permissionService, adminMenuPluginManager, urlHelperFactory, workContext)
    {}
    #endregion


    protected override async Task FillBaseRootAsync()
    {
        await base.FillBaseRootAsync();

        var catalog = _baseRootMenuItem.ChildNodes.FirstOrDefault(x => x.SystemName == "Catalog");
        var sales = _baseRootMenuItem.ChildNodes.FirstOrDefault(x => x.SystemName == "Sales");

        if (catalog != null)
        {
            catalog.ChildNodes.Add(new AdminMenuItem
            {
                SystemName = "MasterProducts",
                Title = await _localizationService.GetResourceAsync("Custom.Admin.Catalog.MasterProducts"),
                Url = GetMenuItemUrl("MasterProduct", "List"),
                IconClass = "far fa-dot-circle"
            });

            catalog.ChildNodes.Add(new AdminMenuItem
            {
                SystemName = "MasterProductTags",
                Title = await _localizationService.GetResourceAsync("Custom.Admin.Catalog.MasterProductTags"),
                Url = GetMenuItemUrl("MasterProduct", "ProductTags"),
                IconClass = "far fa-dot-circle"
            });

            catalog.ChildNodes.Add(new AdminMenuItem
            {
                SystemName = "MasterProductReviews",
                Title = await _localizationService.GetResourceAsync("Custom.Admin.Catalog.MasterProductReviews"),
                Url = GetMenuItemUrl("MasterProductReview", "List"),
                IconClass = "far fa-dot-circle"
            });
        }

        if (sales != null)
        {
            sales.ChildNodes.Add(new AdminMenuItem
            {
                SystemName = "MasterOrders",
                Title = await _localizationService.GetResourceAsync("Custom.Admin.Sales.MasterOrders"),
                Url = GetMenuItemUrl("MasterOrder", "List"),
                IconClass = "far fa-dot-circle"
            });
        }

    }
}
