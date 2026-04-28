using System.Text.Json;

namespace GatewaySakila.Modules.Customer;

public class CustomerProxyService(HttpClient http)
{
    private static readonly JsonSerializerOptions Opts = new() { PropertyNameCaseInsensitive = true };

    private async Task<T> Get<T>(string path) =>
        await http.GetFromJsonAsync<T>(path, Opts) ?? throw new Exception("Empty response");

    private async Task<T> Post<T>(string path, object body)
    {
        var r = await http.PostAsJsonAsync(path, body);
        return (await r.Content.ReadFromJsonAsync<T>(Opts))!;
    }

    private async Task<T> Patch<T>(string path, object body)
    {
        var r = await http.PatchAsJsonAsync(path, body);
        return (await r.Content.ReadFromJsonAsync<T>(Opts))!;
    }

    private async Task<T> Put<T>(string path, object body)
    {
        var r = await http.PutAsJsonAsync(path, body);
        return (await r.Content.ReadFromJsonAsync<T>(Opts))!;
    }

    private Task Delete(string path) => http.DeleteAsync(path);

    // ── Country
    public Task<object> GetCountries() => Get<object>("country");
    public Task<object> GetCountry(short id) => Get<object>($"country/{id}");
    public Task<object> CreateCountry(object dto) => Post<object>("country", dto);
    public Task<object> UpdateCountry(short id, object dto) => Put<object>($"country/{id}", dto);
    public Task DeleteCountry(short id) => Delete($"country/{id}");

    // ── City
    public Task<object> GetCities() => Get<object>("city");
    public Task<object> GetCity(short id) => Get<object>($"city/{id}");
    public Task<object> CreateCity(object dto) => Post<object>("city", dto);
    public Task<object> UpdateCity(short id, object dto) => Put<object>($"city/{id}", dto);
    public Task DeleteCity(short id) => Delete($"city/{id}");

    // ── Address
    public Task<object> GetAddresses() => Get<object>("address");
    public Task<object> GetAddress(short id) => Get<object>($"address/{id}");
    public Task<object> CreateAddress(object dto) => Post<object>("address", dto);
    public Task<object> UpdateAddress(short id, object dto) => Patch<object>($"address/{id}", dto);
    public Task DeleteAddress(short id) => Delete($"address/{id}");

    // ── Customer
    public Task<object> GetCustomers() => Get<object>("customer");
    public Task<object> GetCustomer(short id) => Get<object>($"customer/{id}");
    public Task<object> CreateCustomer(object dto) => Post<object>("customer", dto);
    public Task<object> UpdateCustomer(short id, object dto) => Patch<object>($"customer/{id}", dto);
    public Task DeleteCustomer(short id) => Delete($"customer/{id}");
}
