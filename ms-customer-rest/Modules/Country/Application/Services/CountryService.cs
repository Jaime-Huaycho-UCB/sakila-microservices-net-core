using Microsoft.EntityFrameworkCore;
using CountryEntity = MsCustomerRest.Domain.Country;
using MsCustomerRest.Infrastructure.Persistence;
using MsCustomerRest.Modules.Country.Application.DTOs;
using MsCustomerRest.Modules.Country.Interfaces;
using MsCustomerRest.Shared.Domain.Exceptions;

namespace MsCustomerRest.Modules.Country.Application.Services;

public class CountryService(AppDbContext db) : ICountryService
{
    public async Task<IEnumerable<CountryResponseDto>> FindAll() =>
        await db.Countries.Select(c => new CountryResponseDto(c)).ToListAsync();

    public async Task<CountryResponseDto> FindOne(short id)
    {
        var country = await db.Countries.FindAsync(id)
            ?? throw new HttpException(404, new { message = $"Country con id {id} no encontrado" });
        return new CountryResponseDto(country);
    }

    public async Task<CountryResponseDto> Create(CreateCountryDto dto)
    {
        var country = new CountryEntity { Name = dto.Country, LastUpdate = DateTime.UtcNow };
        db.Countries.Add(country);
        await db.SaveChangesAsync();
        return new CountryResponseDto(country);
    }

    public async Task<CountryResponseDto> Update(short id, UpdateCountryDto dto)
    {
        var country = await db.Countries.FindAsync(id)
            ?? throw new HttpException(404, new { message = $"Country con id {id} no encontrado" });
        if (dto.Country != null) country.Name = dto.Country;
        country.LastUpdate = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return new CountryResponseDto(country);
    }

    public async Task Remove(short id)
    {
        var country = await db.Countries.FindAsync(id)
            ?? throw new HttpException(404, new { message = $"Country con id {id} no encontrado" });
        db.Countries.Remove(country);
        await db.SaveChangesAsync();
    }
}
