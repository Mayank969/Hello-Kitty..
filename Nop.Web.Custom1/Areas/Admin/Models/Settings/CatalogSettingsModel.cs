using Nop.Web.Framework.Mvc.ModelBinding;

namespace Nop.Web.Areas.Admin.Models.Settings;

public partial record CatalogSettingsModel
{

    [NopResourceDisplayName("Admin.Configuration.Settings.Catalog.ShowMasterProductOnly")]
    public bool ShowMasterProductsOnly { get; set; }
    public bool ShowMasterProductsOnly_OverrideForStore { get; set; }

}
