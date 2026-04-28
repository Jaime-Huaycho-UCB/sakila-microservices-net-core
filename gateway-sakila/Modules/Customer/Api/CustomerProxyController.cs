using GatewaySakila.Shared.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GatewaySakila.Modules.Customer.Api;

[Route("api/customer")]
[Authorize]
public class CustomerProxyController(CustomerProxyService proxy) : BaseController
{
    // ── Country
    [HttpGet("country")] public async Task<IActionResult> GetCountries() => Ok(await proxy.GetCountries());
    [HttpGet("country/{id}")] public async Task<IActionResult> GetCountry(short id) => Ok(await proxy.GetCountry(id));
    [HttpPost("country")] public async Task<IActionResult> CreateCountry([FromBody] object dto) => Ok(await proxy.CreateCountry(dto));
    [HttpPut("country/{id}")] public async Task<IActionResult> UpdateCountry(short id, [FromBody] object dto) => Ok(await proxy.UpdateCountry(id, dto));
    [HttpDelete("country/{id}")] public async Task<IActionResult> DeleteCountry(short id) { await proxy.DeleteCountry(id); return NoContent(); }

    // ── City
    [HttpGet("city")] public async Task<IActionResult> GetCities() => Ok(await proxy.GetCities());
    [HttpGet("city/{id}")] public async Task<IActionResult> GetCity(short id) => Ok(await proxy.GetCity(id));
    [HttpPost("city")] public async Task<IActionResult> CreateCity([FromBody] object dto) => Ok(await proxy.CreateCity(dto));
    [HttpPut("city/{id}")] public async Task<IActionResult> UpdateCity(short id, [FromBody] object dto) => Ok(await proxy.UpdateCity(id, dto));
    [HttpDelete("city/{id}")] public async Task<IActionResult> DeleteCity(short id) { await proxy.DeleteCity(id); return NoContent(); }

    // ── Address
    [HttpGet("address")] public async Task<IActionResult> GetAddresses() => Ok(await proxy.GetAddresses());
    [HttpGet("address/{id}")] public async Task<IActionResult> GetAddress(short id) => Ok(await proxy.GetAddress(id));
    [HttpPost("address")] public async Task<IActionResult> CreateAddress([FromBody] object dto) => Ok(await proxy.CreateAddress(dto));
    [HttpPatch("address/{id}")] public async Task<IActionResult> UpdateAddress(short id, [FromBody] object dto) => Ok(await proxy.UpdateAddress(id, dto));
    [HttpDelete("address/{id}")] public async Task<IActionResult> DeleteAddress(short id) { await proxy.DeleteAddress(id); return NoContent(); }

    // ── Customer (root)
    [HttpGet] public async Task<IActionResult> GetCustomers() => Ok(await proxy.GetCustomers());
    [HttpGet("{id}")] public async Task<IActionResult> GetCustomer(short id) => Ok(await proxy.GetCustomer(id));
    [HttpPost] public async Task<IActionResult> CreateCustomer([FromBody] object dto) => Ok(await proxy.CreateCustomer(dto));
    [HttpPatch("{id}")] public async Task<IActionResult> UpdateCustomer(short id, [FromBody] object dto) => Ok(await proxy.UpdateCustomer(id, dto));
    [HttpDelete("{id}")] public async Task<IActionResult> DeleteCustomer(short id) { await proxy.DeleteCustomer(id); return NoContent(); }
}
