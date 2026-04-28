using MsCustomerRest.Modules.Address.Application.Services;
using MsCustomerRest.Modules.Address.Interfaces;

namespace MsCustomerRest.Modules.Address.Infrastructure;

public static class AddressExtension
{
    public static IServiceCollection AddAddressExtension(this IServiceCollection services)
    {
        services.AddScoped<IAddressService, AddressService>();
        return services;
    }
}
