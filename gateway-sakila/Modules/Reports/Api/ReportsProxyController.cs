using GatewaySakila.Shared.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GatewaySakila.Modules.Reports.Api;

[Route("api/reports")]
[Authorize]
public class ReportsProxyController(ReportsProxyService proxy) : BaseController
{
    [HttpGet("film-list")] public async Task<IActionResult> FilmList() => Ok(await proxy.GetFilmList());
    [HttpGet("nicer-film-list")] public async Task<IActionResult> NicerFilmList() => Ok(await proxy.GetNicerFilmList());
    [HttpGet("actor-info")] public async Task<IActionResult> ActorInfo() => Ok(await proxy.GetActorInfo());
    [HttpGet("sales-by-store")] public async Task<IActionResult> SalesByStore() => Ok(await proxy.GetSalesByStore());
    [HttpGet("sales-by-film-category")] public async Task<IActionResult> SalesByFilmCategory() => Ok(await proxy.GetSalesByFilmCategory());
    [HttpGet("staff-list")] public async Task<IActionResult> StaffList() => Ok(await proxy.GetStaffList());
    [HttpGet("customer-list")] public async Task<IActionResult> CustomerList() => Ok(await proxy.GetCustomerList());
}
