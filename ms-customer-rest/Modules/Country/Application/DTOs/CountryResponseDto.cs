using CountryEntity = MsCustomerRest.Domain.Country;

namespace MsCustomerRest.Modules.Country.Application.DTOs;

public class CountryResponseDto
{
    public short Id { get; set; }
    public string Country { get; set; } = null!;
    public DateTime LastUpdate { get; set; }

    public CountryResponseDto() { }
    public CountryResponseDto(CountryEntity c) { Id = c.Id; Country = c.Name; LastUpdate = c.LastUpdate; }
}
