using System.Text.Json;

namespace GatewaySakila.Modules.Business;

public class BusinessProxyService(HttpClient http, IConfiguration config)
{
    private readonly string _graphqlUrl = config["Microservices:BusinessGraphqlUrl"]!;
    private static readonly JsonSerializerOptions Opts = new() { PropertyNameCaseInsensitive = true };

    private async Task<object> Query(string query, object? variables = null)
    {
        var body = new { query, variables };
        var r = await http.PostAsJsonAsync(_graphqlUrl, body);
        var json = await r.Content.ReadFromJsonAsync<JsonElement>();
        if (json.TryGetProperty("errors", out var errors))
            throw new Exception(errors[0].GetProperty("message").GetString());
        return json.GetProperty("data");
    }

    // ── Store
    public Task<object> GetStores() => Query("{ stores { id managerStaffId addressId lastUpdate } }");
    public Task<object> GetStore(byte id) => Query("query($id:Byte!){store(id:$id){id managerStaffId addressId lastUpdate}}", new { id });
    public Task<object> CreateStore(object dto) => Query("mutation($i:CreateStoreInput!){createStore(input:$i){id managerStaffId addressId lastUpdate}}", new { i = dto });
    public Task<object> UpdateStore(byte id, object dto) => Query("mutation($id:Byte!,$i:UpdateStoreInput!){updateStore(id:$id,input:$i){id managerStaffId addressId lastUpdate}}", new { id, i = dto });
    public Task<object> DeleteStore(byte id) => Query("mutation($id:Byte!){removeStore(id:$id)}", new { id });

    // ── Staff
    public Task<object> GetStaffList() => Query("{ staffList { id firstName lastName addressId email storeId active username lastUpdate } }");
    public Task<object> GetStaff(byte id) => Query("query($id:Byte!){staff(id:$id){id firstName lastName addressId email storeId active username lastUpdate}}", new { id });
    public Task<object> CreateStaff(object dto) => Query("mutation($i:CreateStaffInput!){createStaff(input:$i){id firstName lastName email username lastUpdate}}", new { i = dto });
    public Task<object> UpdateStaff(byte id, object dto) => Query("mutation($id:Byte!,$i:UpdateStaffInput!){updateStaff(id:$id,input:$i){id firstName lastName email username lastUpdate}}", new { id, i = dto });
    public Task<object> DeleteStaff(byte id) => Query("mutation($id:Byte!){removeStaff(id:$id)}", new { id });

    // ── Rental
    public Task<object> GetRentals() => Query("{ rentals { id rentalDate inventoryId customerId returnDate staffId lastUpdate } }");
    public Task<object> GetRental(int id) => Query("query($id:Int!){rental(id:$id){id rentalDate inventoryId customerId returnDate staffId lastUpdate}}", new { id });
    public Task<object> CreateRental(object dto) => Query("mutation($i:CreateRentalInput!){createRental(input:$i){id rentalDate inventoryId customerId returnDate staffId lastUpdate}}", new { i = dto });
    public Task<object> UpdateRental(int id, object dto) => Query("mutation($id:Int!,$i:UpdateRentalInput!){updateRental(id:$id,input:$i){id rentalDate inventoryId customerId returnDate staffId lastUpdate}}", new { id, i = dto });
    public Task<object> DeleteRental(int id) => Query("mutation($id:Int!){removeRental(id:$id)}", new { id });

    // ── Payment
    public Task<object> GetPayments() => Query("{ payments { id customerId staffId rentalId amount paymentDate lastUpdate } }");
    public Task<object> GetPayment(short id) => Query("query($id:Short!){payment(id:$id){id customerId staffId rentalId amount paymentDate lastUpdate}}", new { id });
    public Task<object> CreatePayment(object dto) => Query("mutation($i:CreatePaymentInput!){createPayment(input:$i){id customerId staffId rentalId amount paymentDate lastUpdate}}", new { i = dto });
    public Task<object> UpdatePayment(short id, object dto) => Query("mutation($id:Short!,$i:UpdatePaymentInput!){updatePayment(id:$id,input:$i){id customerId staffId rentalId amount paymentDate lastUpdate}}", new { id, i = dto });
    public Task<object> DeletePayment(short id) => Query("mutation($id:Short!){removePayment(id:$id)}", new { id });
}
