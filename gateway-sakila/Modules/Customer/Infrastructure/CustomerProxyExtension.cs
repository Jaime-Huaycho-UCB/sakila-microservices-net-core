using GatewaySakila.Modules.Customer;

namespace GatewaySakila.Modules.Customer.Infrastructure;

public static class CustomerProxyExtension
{
    public static IServiceCollection AddCustomerProxyExtension(this IServiceCollection services, IConfiguration config)
    {
        services.AddHttpClient<CustomerProxyService>(c =>
            c.BaseAddress = new Uri(config["Microservices:CustomerUrl"]!));
        return services;
    }
}
