using Nop.Core.Infrastructure;
using Nop.Web.Areas.Admin.Controllers;
using Nop.Web.Areas.Admin.Factories;
using Nop.Web.Controllers;
using Nop.Web.Custom1.Areas.Admin.Factories;
using Nop.Web.Custom1.Controllers;
using Nop.Web.Factories;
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
            //services.AddScoped<Factories.IMasterProductModelFactory, Factories.MasterProductModelFactory>();
            services.AddScoped<ICatalogModelFactory, CatalogModelFactoryCustom>();
            services.AddScoped<IMasterOrderModelFactory, MasterOrderModelFactory>();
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
