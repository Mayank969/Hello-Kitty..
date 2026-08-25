using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.Extensions.FileProviders;
using Nop.Core.Infrastructure;
using Nop.Web.Areas.Admin.Controllers;
using Microsoft.AspNetCore.Mvc.Razor.RuntimeCompilation;
using Nop.Web.Controllers;
using Nop.Web.Custom1.Areas.Admin.Factories;
using Nop.Web.Custom1.Controllers;
using Nop.Web.Factories;
using HomeController = Nop.Web.Controllers.HomeController;
using IMasterProductModelFactory = Nop.Web.Custom1.Areas.Admin.Factories.IMasterProductModelFactory;
using MasterProductModelFactory = Nop.Web.Custom1.Areas.Admin.Factories.MasterProductModelFactory;

namespace Nop.Web.Custom1.Infrastructure
{
    public partial class StartupCustom : INopStartup
    {
        /// <summary>
        /// Add and configure any of the middleware
        /// </summary>
        /// <param name="services">Collection of service descriptors</param>
        /// <param name="configuration">Configuration of the application</param>
        public virtual void ConfigureServices(IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IMasterProductModelFactory, MasterProductModelFactory>();
            services.AddScoped<IMasterProductReviewModelFactory, MasterProductReviewModelFactory>();
            services.AddScoped<SettingController, SettingCustomController>();
            services.AddScoped<CatalogController, CatalogCustomController>();
            services.AddScoped<ICatalogModelFactory, CatalogModelFactoryCustom>();
            services.AddScoped<IMasterOrderModelFactory, MasterOrderModelFactory>();
            services.Configure<MvcRazorRuntimeCompilationOptions>(options =>
            {
                var dir = new DirectoryInfo(AppContext.BaseDirectory);
                while (dir != null && dir.Name != "src")
                {
                    dir = dir.Parent;
                }

                if (dir != null)
                {
                    var customViewsPath = Path.Combine(dir.FullName, "Nop.Web.Custom1");
                    if (Directory.Exists(customViewsPath))
                    {
                        options.FileProviders.Add(new PhysicalFileProvider(customViewsPath));
                    }
                }
            });
        }

        /// <summary>
        /// Configure the using of added middleware
        /// </summary>
        /// <param name="application">Builder for configuring an application's request pipeline</param>
        public virtual void Configure(IApplicationBuilder application)
        {
        }

        /// <summary>
        /// Gets order of this startup configuration implementation
        /// </summary>
        public int Order => 2003;

    }
}
