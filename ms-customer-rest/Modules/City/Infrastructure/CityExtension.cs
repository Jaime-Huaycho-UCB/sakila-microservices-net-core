using MsCustomerRest.Modules.City.Application.Services;
using MsCustomerRest.Modules.City.Interfaces;

namespace MsCustomerRest.Modules.City.Infrastructure;

public static class CityExtension
{
    public static IServiceCollection AddCityExtension(this IServiceCollection services)
    {
        services.AddScoped<ICityService, CityService>();
        return services;
    }
}
