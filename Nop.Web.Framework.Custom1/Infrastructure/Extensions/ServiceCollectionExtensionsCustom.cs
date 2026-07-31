using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.Extensions.DependencyInjection;
using Nop.Data;
using Nop.Web.Framework.Custom1.Themes;

namespace Nop.Web.Framework.Custom1.Infrastructure.Extensions
{
    public static partial class ServiceCollectionExtensionsCustom
    {

        /// <summary>
        /// Adds services required for admin custom views support
        /// </summary>
        /// <param name="services">Collection of service descriptors</param>
        public static void AddAdminCustomViews(this IServiceCollection services)
        {
            if (!DataSettingsManager.IsDatabaseInstalled())
                return;

            //custom views support
            services.Configure<RazorViewEngineOptions>(options =>
            {
                options.ViewLocationExpanders.Add(new AdminViewLocationExpanderCustom());
            });
        }

    }
}
