using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Nop.Core.Infrastructure;
using Tmotions.Plugin.Payments.StripeInvoice.Services;

namespace Tmotions.Plugin.Payments.StripeInvoice.Infrastructure;

public class StripeInvoiceStartup : INopStartup
{
    public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IStripeService, StripeService>();
    }

    public void Configure(IApplicationBuilder application)
    {
    }

    public int Order => 1000;
}