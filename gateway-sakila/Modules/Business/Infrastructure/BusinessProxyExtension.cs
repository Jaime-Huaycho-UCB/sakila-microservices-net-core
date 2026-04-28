namespace GatewaySakila.Modules.Business.Infrastructure;

public static class BusinessProxyExtension
{
    public static IServiceCollection AddBusinessProxyExtension(this IServiceCollection services, IConfiguration config)
    {
        services.AddHttpClient<BusinessProxyService>(c =>
            c.BaseAddress = new Uri(config["Microservices:BusinessGraphqlUrl"]!));
        return services;
    }
}
