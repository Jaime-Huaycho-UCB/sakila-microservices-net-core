using Microsoft.EntityFrameworkCore;
using CustomerEntity = MsCustomerRest.Domain.Customer;
using MsCustomerRest.Infrastructure.Persistence;
using MsCustomerRest.Modules.Customer.Application.DTOs;
using MsCustomerRest.Modules.Customer.Interfaces;
using MsCustomerRest.Shared.Domain.Exceptions;

namespace MsCustomerRest.Modules.Customer.Application.Services;

public class CustomerService(AppDbContext db) : ICustomerService
{
    public async Task<IEnumerable<CustomerResponseDto>> FindAll() =>
        await db.Customers.Include(c => c.Address).ThenInclude(a => a!.City)
            .Select(c => new CustomerResponseDto(c)).ToListAsync();

    public async Task<CustomerResponseDto> FindOne(short id)
    {
        var customer = await db.Customers.Include(c => c.Address).ThenInclude(a => a!.City)
            .FirstOrDefaultAsync(c => c.Id == id)
            ?? throw new HttpException(404, new { message = $"Customer con id {id} no encontrado" });
        return new CustomerResponseDto(customer);
    }

    public async Task<CustomerResponseDto> Create(CreateCustomerDto dto)
    {
        var customer = new CustomerEntity
        {
            FirstName = dto.FirstName, LastName = dto.LastName, Email = dto.Email,
            AddressId = dto.AddressId, Active = dto.Active,
            CreateDate = DateTime.UtcNow, LastUpdate = DateTime.UtcNow
        };
        db.Customers.Add(customer);
        await db.SaveChangesAsync();
        return await FindOne(customer.Id);
    }

    public async Task<CustomerResponseDto> Update(short id, UpdateCustomerDto dto)
    {
        var customer = await db.Customers.FindAsync(id)
            ?? throw new HttpException(404, new { message = $"Customer con id {id} no encontrado" });
        if (dto.FirstName != null) customer.FirstName = dto.FirstName;
        if (dto.LastName != null) customer.LastName = dto.LastName;
        if (dto.Email != null) customer.Email = dto.Email;
        if (dto.AddressId.HasValue) customer.AddressId = dto.AddressId.Value;
        if (dto.Active.HasValue) customer.Active = dto.Active.Value;
        customer.LastUpdate = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return await FindOne(id);
    }

    public async Task Remove(short id)
    {
        var customer = await db.Customers.FindAsync(id)
            ?? throw new HttpException(404, new { message = $"Customer con id {id} no encontrado" });
        db.Customers.Remove(customer);
        await db.SaveChangesAsync();
    }
}
