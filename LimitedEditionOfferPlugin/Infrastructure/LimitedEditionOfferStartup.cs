using LimitedEditionOfferPlugin.Factories;
using LimitedEditionOfferPlugin.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Nop.Core.Infrastructure;

namespace LimitedEditionOfferPlugin.Infrastructure;

public class LimitedEditionOfferStartup : INopStartup
{
    public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<ILimitedEditionOfferService, LimitedEditionOfferService>();
        services.AddScoped<ILimitedEditionOfferFactory, LimitedEditionOfferFactory>();
    }

    public void Configure(IApplicationBuilder application)
    {
    }

    public int Order => 1000;
}