namespace GatewaySakila.Modules.Inventory.Infrastructure;

public static class InventoryProxyExtension
{
    public static IServiceCollection AddInventoryProxyExtension(this IServiceCollection services, IConfiguration config)
    {
        services.AddHttpClient<InventoryProxyService>();
        return services;
    }
}
