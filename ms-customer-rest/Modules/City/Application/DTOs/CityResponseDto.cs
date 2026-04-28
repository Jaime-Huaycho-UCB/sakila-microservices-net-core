using CityEntity = MsCustomerRest.Domain.City;
using MsCustomerRest.Modules.Country.Application.DTOs;

namespace MsCustomerRest.Modules.City.Application.DTOs;

public class CityResponseDto
{
    public short Id { get; set; }
    public string City { get; set; } = null!;
    public short CountryId { get; set; }
    public CountryResponseDto? Country { get; set; }
    public DateTime LastUpdate { get; set; }

    public CityResponseDto() { }
    public CityResponseDto(CityEntity c)
    {
        Id = c.Id; City = c.Name; CountryId = c.CountryId; LastUpdate = c.LastUpdate;
        if (c.Country != null) Country = new CountryResponseDto(c.Country);
    }
}
