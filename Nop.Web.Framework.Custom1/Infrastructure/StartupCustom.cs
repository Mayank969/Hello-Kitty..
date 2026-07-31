using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Nop.Core.Infrastructure;
using Nop.Web.Framework.Custom.Menu.Custom;
using Nop.Web.Framework.Menu;

namespace Nop.Web.Framework.Custom.Infrastructure
{
    public partial class StartupCustom : INopStartup
    {
        public virtual void Configure(IApplicationBuilder application)
        {
        }

        void INopStartup.ConfigureServices(IServiceCollection services, IConfiguration configuration)
        {
            //Overridden base Startup
            services.AddScoped<IAdminMenu, AdminMenuCustom>();
        }

        // Execute after NopStartup (2000)
        public int Order => 3000;
    }
}


