using Microsoft.EntityFrameworkCore;
using MsReportsWebsocket.Infrastructure.Persistence;

namespace MsReportsWebsocket.Modules.Reports.Application.Services;

public class ReportsService(AppDbContext db)
{
    private async Task<List<Dictionary<string, object?>>> QueryView(string view)
    {
        var conn = db.Database.GetDbConnection();
        await conn.OpenAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = $"SELECT * FROM {view}";
        using var reader = await cmd.ExecuteReaderAsync();
        var results = new List<Dictionary<string, object?>>();
        while (await reader.ReadAsync())
        {
            var row = new Dictionary<string, object?>();
            for (int i = 0; i < reader.FieldCount; i++)
                row[reader.GetName(i)] = reader.IsDBNull(i) ? null : reader.GetValue(i);
            results.Add(row);
        }
        await conn.CloseAsync();
        return results;
    }

    public Task<List<Dictionary<string, object?>>> GetFilmList() => QueryView("film_list");
    public Task<List<Dictionary<string, object?>>> GetNicerFilmList() => QueryView("nicer_but_slower_film_list");
    public Task<List<Dictionary<string, object?>>> GetActorInfo() => QueryView("actor_info");
    public Task<List<Dictionary<string, object?>>> GetSalesByStore() => QueryView("sales_by_store");
    public Task<List<Dictionary<string, object?>>> GetSalesByFilmCategory() => QueryView("sales_by_film_category");
    public Task<List<Dictionary<string, object?>>> GetStaffList() => QueryView("staff_list");
    public Task<List<Dictionary<string, object?>>> GetCustomerList() => QueryView("customer_list");
}
