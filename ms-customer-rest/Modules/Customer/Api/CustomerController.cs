using Microsoft.AspNetCore.Mvc;
using MsCustomerRest.Modules.Customer.Application.DTOs;
using MsCustomerRest.Modules.Customer.Interfaces;
using MsCustomerRest.Shared.Infrastructure;

namespace MsCustomerRest.Modules.Customer.Api;

[Route("api/customer")]
public class CustomerController(ICustomerService service) : BaseController
{
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await service.FindAll());

    [HttpGet("{id}")]
    public async Task<IActionResult> GetOne(short id) => Ok(await service.FindOne(id));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCustomerDto dto)
    {
        var result = await service.Create(dto);
        return CreatedAtAction(nameof(GetOne), new { id = result.Id }, result);
    }

    [HttpPatch("{id}")]
    public async Task<IActionResult> Update(short id, [FromBody] UpdateCustomerDto dto) =>
        Ok(await service.Update(id, dto));

    [HttpDelete("{id}")]
    public async Task<IActionResult> Remove(short id)
    {
        await service.Remove(id);
        return NoContent();
    }
}
