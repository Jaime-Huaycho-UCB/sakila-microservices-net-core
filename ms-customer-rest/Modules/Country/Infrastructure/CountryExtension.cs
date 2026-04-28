using MsCustomerRest.Modules.Country.Application.Services;
using MsCustomerRest.Modules.Country.Interfaces;

namespace MsCustomerRest.Modules.Country.Infrastructure;

public static class CountryExtension
{
    public static IServiceCollection AddCountryExtension(this IServiceCollection services)
    {
        services.AddScoped<ICountryService, CountryService>();
        return services;
    }
}
