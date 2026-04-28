using Microsoft.AspNetCore.SignalR;
using MsReportsWebsocket.Modules.Reports.Application.Services;

namespace MsReportsWebsocket.Modules.Reports.Hubs;

public class ReportsHub(ReportsService service) : Hub
{
    public async Task<List<Dictionary<string, object?>>> GetFilmList() =>
        await service.GetFilmList();

    public async Task<List<Dictionary<string, object?>>> GetNicerFilmList() =>
        await service.GetNicerFilmList();

    public async Task<List<Dictionary<string, object?>>> GetActorInfo() =>
        await service.GetActorInfo();

    public async Task<List<Dictionary<string, object?>>> GetSalesByStore() =>
        await service.GetSalesByStore();

    public async Task<List<Dictionary<string, object?>>> GetSalesByFilmCategory() =>
        await service.GetSalesByFilmCategory();

    public async Task<List<Dictionary<string, object?>>> GetStaffList() =>
        await service.GetStaffList();

    public async Task<List<Dictionary<string, object?>>> GetCustomerList() =>
        await service.GetCustomerList();
}
