using Microsoft.AspNetCore.SignalR.Client;

namespace GatewaySakila.Modules.Reports;

public class ReportsProxyService : IAsyncDisposable
{
    private readonly HubConnection _connection;

    public ReportsProxyService(IConfiguration config)
    {
        _connection = new HubConnectionBuilder()
            .WithUrl(config["Microservices:ReportsHubUrl"]!)
            .WithAutomaticReconnect()
            .Build();
    }

    private async Task EnsureConnected()
    {
        if (_connection.State == HubConnectionState.Disconnected)
            await _connection.StartAsync();
    }

    private async Task<object> Invoke(string method)
    {
        await EnsureConnected();
        return await _connection.InvokeAsync<object>(method);
    }

    public Task<object> GetFilmList() => Invoke("GetFilmList");
    public Task<object> GetNicerFilmList() => Invoke("GetNicerFilmList");
    public Task<object> GetActorInfo() => Invoke("GetActorInfo");
    public Task<object> GetSalesByStore() => Invoke("GetSalesByStore");
    public Task<object> GetSalesByFilmCategory() => Invoke("GetSalesByFilmCategory");
    public Task<object> GetStaffList() => Invoke("GetStaffList");
    public Task<object> GetCustomerList() => Invoke("GetCustomerList");

    public async ValueTask DisposeAsync() => await _connection.DisposeAsync();
}
