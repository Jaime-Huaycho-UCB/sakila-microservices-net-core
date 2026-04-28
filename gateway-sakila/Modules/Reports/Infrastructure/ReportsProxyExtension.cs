namespace GatewaySakila.Modules.Reports.Infrastructure;

public static class ReportsProxyExtension
{
    public static IServiceCollection AddReportsProxyExtension(this IServiceCollection services)
    {
        services.AddSingleton<ReportsProxyService>();
        return services;
    }
}
