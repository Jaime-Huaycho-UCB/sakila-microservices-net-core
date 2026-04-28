using GatewaySakila.Shared.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GatewaySakila.Modules.Inventory.Api;

[Route("api/inventory")]
[Authorize]
public class InventoryProxyController(InventoryProxyService proxy) : BaseController
{
    // ── Actor
    [HttpGet("actor")] public async Task<IActionResult> GetActors() => Ok(await proxy.GetActors());
    [HttpGet("actor/{id}")] public async Task<IActionResult> GetActor(short id) => Ok(await proxy.GetActor(id));
    [HttpPost("actor")] public async Task<IActionResult> CreateActor([FromBody] object dto) => Ok(await proxy.CreateActor(dto));
    [HttpPut("actor/{id}")] public async Task<IActionResult> UpdateActor(short id, [FromBody] object dto) => Ok(await proxy.UpdateActor(id, dto));
    [HttpDelete("actor/{id}")] public async Task<IActionResult> DeleteActor(short id) { await proxy.DeleteActor(id); return NoContent(); }

    // ── Category
    [HttpGet("category")] public async Task<IActionResult> GetCategories() => Ok(await proxy.GetCategories());
    [HttpGet("category/{id}")] public async Task<IActionResult> GetCategory(byte id) => Ok(await proxy.GetCategory(id));
    [HttpPost("category")] public async Task<IActionResult> CreateCategory([FromBody] object dto) => Ok(await proxy.CreateCategory(dto));
    [HttpPut("category/{id}")] public async Task<IActionResult> UpdateCategory(byte id, [FromBody] object dto) => Ok(await proxy.UpdateCategory(id, dto));
    [HttpDelete("category/{id}")] public async Task<IActionResult> DeleteCategory(byte id) { await proxy.DeleteCategory(id); return NoContent(); }

    // ── Language
    [HttpGet("language")] public async Task<IActionResult> GetLanguages() => Ok(await proxy.GetLanguages());
    [HttpGet("language/{id}")] public async Task<IActionResult> GetLanguage(byte id) => Ok(await proxy.GetLanguage(id));
    [HttpPost("language")] public async Task<IActionResult> CreateLanguage([FromBody] object dto) => Ok(await proxy.CreateLanguage(dto));
    [HttpPut("language/{id}")] public async Task<IActionResult> UpdateLanguage(byte id, [FromBody] object dto) => Ok(await proxy.UpdateLanguage(id, dto));
    [HttpDelete("language/{id}")] public async Task<IActionResult> DeleteLanguage(byte id) { await proxy.DeleteLanguage(id); return NoContent(); }

    // ── Film
    [HttpGet("film")] public async Task<IActionResult> GetFilms() => Ok(await proxy.GetFilms());
    [HttpGet("film/{id}")] public async Task<IActionResult> GetFilm(short id) => Ok(await proxy.GetFilm(id));
    [HttpPost("film")] public async Task<IActionResult> CreateFilm([FromBody] object dto) => Ok(await proxy.CreateFilm(dto));
    [HttpPut("film/{id}")] public async Task<IActionResult> UpdateFilm(short id, [FromBody] object dto) => Ok(await proxy.UpdateFilm(id, dto));
    [HttpDelete("film/{id}")] public async Task<IActionResult> DeleteFilm(short id) { await proxy.DeleteFilm(id); return NoContent(); }

    // ── Inventory (root)
    [HttpGet] public async Task<IActionResult> GetInventories() => Ok(await proxy.GetInventories());
    [HttpGet("{id}")] public async Task<IActionResult> GetInventory(int id) => Ok(await proxy.GetInventory(id));
    [HttpPost] public async Task<IActionResult> CreateInventory([FromBody] object dto) => Ok(await proxy.CreateInventory(dto));
    [HttpPut("{id}")] public async Task<IActionResult> UpdateInventory(int id, [FromBody] object dto) => Ok(await proxy.UpdateInventory(id, dto));
    [HttpDelete("{id}")] public async Task<IActionResult> DeleteInventory(int id) { await proxy.DeleteInventory(id); return NoContent(); }
}
