using MsCustomerRest.Modules.City.Application.DTOs;

namespace MsCustomerRest.Modules.City.Interfaces;

public interface ICityService
{
    Task<IEnumerable<CityResponseDto>> FindAll();
    Task<CityResponseDto> FindOne(short id);
    Task<CityResponseDto> Create(CreateCityDto dto);
    Task<CityResponseDto> Update(short id, UpdateCityDto dto);
    Task Remove(short id);
}
