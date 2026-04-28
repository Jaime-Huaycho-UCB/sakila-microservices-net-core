using MsCustomerRest.Modules.Customer.Application.Services;
using MsCustomerRest.Modules.Customer.Interfaces;

namespace MsCustomerRest.Modules.Customer.Infrastructure;

public static class CustomerExtension
{
    public static IServiceCollection AddCustomerExtension(this IServiceCollection services)
    {
        services.AddScoped<ICustomerService, CustomerService>();
        return services;
    }
}
