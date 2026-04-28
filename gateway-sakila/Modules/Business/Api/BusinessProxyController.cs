using GatewaySakila.Shared.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GatewaySakila.Modules.Business.Api;

[Route("api/business")]
[Authorize]
public class BusinessProxyController(BusinessProxyService proxy) : BaseController
{
    // ── Store
    [HttpGet("store")] public async Task<IActionResult> GetStores() => Ok(await proxy.GetStores());
    [HttpGet("store/{id}")] public async Task<IActionResult> GetStore(byte id) => Ok(await proxy.GetStore(id));
    [HttpPost("store")] public async Task<IActionResult> CreateStore([FromBody] object dto) => Ok(await proxy.CreateStore(dto));
    [HttpPut("store/{id}")] public async Task<IActionResult> UpdateStore(byte id, [FromBody] object dto) => Ok(await proxy.UpdateStore(id, dto));
    [HttpDelete("store/{id}")] public async Task<IActionResult> DeleteStore(byte id) { await proxy.DeleteStore(id); return NoContent(); }

    // ── Staff
    [HttpGet("staff")] public async Task<IActionResult> GetStaffList() => Ok(await proxy.GetStaffList());
    [HttpGet("staff/{id}")] public async Task<IActionResult> GetStaff(byte id) => Ok(await proxy.GetStaff(id));
    [HttpPost("staff")] public async Task<IActionResult> CreateStaff([FromBody] object dto) => Ok(await proxy.CreateStaff(dto));
    [HttpPut("staff/{id}")] public async Task<IActionResult> UpdateStaff(byte id, [FromBody] object dto) => Ok(await proxy.UpdateStaff(id, dto));
    [HttpDelete("staff/{id}")] public async Task<IActionResult> DeleteStaff(byte id) { await proxy.DeleteStaff(id); return NoContent(); }

    // ── Rental
    [HttpGet("rental")] public async Task<IActionResult> GetRentals() => Ok(await proxy.GetRentals());
    [HttpGet("rental/{id}")] public async Task<IActionResult> GetRental(int id) => Ok(await proxy.GetRental(id));
    [HttpPost("rental")] public async Task<IActionResult> CreateRental([FromBody] object dto) => Ok(await proxy.CreateRental(dto));
    [HttpPut("rental/{id}")] public async Task<IActionResult> UpdateRental(int id, [FromBody] object dto) => Ok(await proxy.UpdateRental(id, dto));
    [HttpDelete("rental/{id}")] public async Task<IActionResult> DeleteRental(int id) { await proxy.DeleteRental(id); return NoContent(); }

    // ── Payment
    [HttpGet("payment")] public async Task<IActionResult> GetPayments() => Ok(await proxy.GetPayments());
    [HttpGet("payment/{id}")] public async Task<IActionResult> GetPayment(short id) => Ok(await proxy.GetPayment(id));
    [HttpPost("payment")] public async Task<IActionResult> CreatePayment([FromBody] object dto) => Ok(await proxy.CreatePayment(dto));
    [HttpPut("payment/{id}")] public async Task<IActionResult> UpdatePayment(short id, [FromBody] object dto) => Ok(await proxy.UpdatePayment(id, dto));
    [HttpDelete("payment/{id}")] public async Task<IActionResult> DeletePayment(short id) { await proxy.DeletePayment(id); return NoContent(); }
}
