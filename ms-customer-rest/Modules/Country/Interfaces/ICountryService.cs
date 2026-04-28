using MsCustomerRest.Modules.Country.Application.DTOs;

namespace MsCustomerRest.Modules.Country.Interfaces;

public interface ICountryService
{
    Task<IEnumerable<CountryResponseDto>> FindAll();
    Task<CountryResponseDto> FindOne(short id);
    Task<CountryResponseDto> Create(CreateCountryDto dto);
    Task<CountryResponseDto> Update(short id, UpdateCountryDto dto);
    Task Remove(short id);
}
