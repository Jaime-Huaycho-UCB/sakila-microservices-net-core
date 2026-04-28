using Microsoft.EntityFrameworkCore;
using AddressEntity = MsCustomerRest.Domain.Address;
using MsCustomerRest.Infrastructure.Persistence;
using MsCustomerRest.Modules.Address.Application.DTOs;
using MsCustomerRest.Modules.Address.Interfaces;
using MsCustomerRest.Shared.Domain.Exceptions;

namespace MsCustomerRest.Modules.Address.Application.Services;

public class AddressService(AppDbContext db) : IAddressService
{
    public async Task<IEnumerable<AddressResponseDto>> FindAll() =>
        await db.Addresses.Include(a => a.City).ThenInclude(c => c!.Country)
            .Select(a => new AddressResponseDto(a)).ToListAsync();

    public async Task<AddressResponseDto> FindOne(short id)
    {
        var addr = await db.Addresses.Include(a => a.City).ThenInclude(c => c!.Country)
            .FirstOrDefaultAsync(a => a.Id == id)
            ?? throw new HttpException(404, new { message = $"Address con id {id} no encontrado" });
        return new AddressResponseDto(addr);
    }

    public async Task<AddressResponseDto> Create(CreateAddressDto dto)
    {
        var addr = new AddressEntity
        {
            Street = dto.Address, Street2 = dto.Address2, District = dto.District,
            CityId = dto.CityId, PostalCode = dto.PostalCode, Phone = dto.Phone,
            LastUpdate = DateTime.UtcNow
        };
        db.Addresses.Add(addr);
        await db.SaveChangesAsync();
        return await FindOne(addr.Id);
    }

    public async Task<AddressResponseDto> Update(short id, UpdateAddressDto dto)
    {
        var addr = await db.Addresses.FindAsync(id)
            ?? throw new HttpException(404, new { message = $"Address con id {id} no encontrado" });
        if (dto.Address != null) addr.Street = dto.Address;
        if (dto.Address2 != null) addr.Street2 = dto.Address2;
        if (dto.District != null) addr.District = dto.District;
        if (dto.CityId.HasValue) addr.CityId = dto.CityId.Value;
        if (dto.PostalCode != null) addr.PostalCode = dto.PostalCode;
        if (dto.Phone != null) addr.Phone = dto.Phone;
        addr.LastUpdate = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return await FindOne(id);
    }

    public async Task Remove(short id)
    {
        var addr = await db.Addresses.FindAsync(id)
            ?? throw new HttpException(404, new { message = $"Address con id {id} no encontrado" });
        db.Addresses.Remove(addr);
        await db.SaveChangesAsync();
    }
}
