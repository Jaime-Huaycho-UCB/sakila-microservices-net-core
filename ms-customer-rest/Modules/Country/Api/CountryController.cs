using Microsoft.AspNetCore.Mvc;
using MsCustomerRest.Modules.Country.Application.DTOs;
using MsCustomerRest.Modules.Country.Interfaces;
using MsCustomerRest.Shared.Infrastructure;

namespace MsCustomerRest.Modules.Country.Api;

[Route("api/country")]
public class CountryController(ICountryService service) : BaseController
{
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await service.FindAll());

    [HttpGet("{id}")]
    public async Task<IActionResult> GetOne(short id) => Ok(await service.FindOne(id));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCountryDto dto)
    {
        var result = await service.Create(dto);
        return CreatedAtAction(nameof(GetOne), new { id = result.Id }, result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(short id, [FromBody] UpdateCountryDto dto) =>
        Ok(await service.Update(id, dto));

    [HttpDelete("{id}")]
    public async Task<IActionResult> Remove(short id)
    {
        await service.Remove(id);
        return NoContent();
    }
}
