using Microsoft.EntityFrameworkCore;
using CityEntity = MsCustomerRest.Domain.City;
using MsCustomerRest.Infrastructure.Persistence;
using MsCustomerRest.Modules.City.Application.DTOs;
using MsCustomerRest.Modules.City.Interfaces;
using MsCustomerRest.Shared.Domain.Exceptions;

namespace MsCustomerRest.Modules.City.Application.Services;

public class CityService(AppDbContext db) : ICityService
{
    public async Task<IEnumerable<CityResponseDto>> FindAll() =>
        await db.Cities.Include(c => c.Country).Select(c => new CityResponseDto(c)).ToListAsync();

    public async Task<CityResponseDto> FindOne(short id)
    {
        var city = await db.Cities.Include(c => c.Country).FirstOrDefaultAsync(c => c.Id == id)
            ?? throw new HttpException(404, new { message = $"City con id {id} no encontrado" });
        return new CityResponseDto(city);
    }

    public async Task<CityResponseDto> Create(CreateCityDto dto)
    {
        var city = new CityEntity { Name = dto.City, CountryId = dto.CountryId, LastUpdate = DateTime.UtcNow };
        db.Cities.Add(city);
        await db.SaveChangesAsync();
        return await FindOne(city.Id);
    }

    public async Task<CityResponseDto> Update(short id, UpdateCityDto dto)
    {
        var city = await db.Cities.FindAsync(id)
            ?? throw new HttpException(404, new { message = $"City con id {id} no encontrado" });
        if (dto.City != null) city.Name = dto.City;
        if (dto.CountryId.HasValue) city.CountryId = dto.CountryId.Value;
        city.LastUpdate = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return await FindOne(id);
    }

    public async Task Remove(short id)
    {
        var city = await db.Cities.FindAsync(id)
            ?? throw new HttpException(404, new { message = $"City con id {id} no encontrado" });
        db.Cities.Remove(city);
        await db.SaveChangesAsync();
    }
}
