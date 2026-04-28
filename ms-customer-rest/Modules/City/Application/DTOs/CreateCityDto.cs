namespace MsCustomerRest.Modules.City.Application.DTOs;

public class CreateCityDto
{
    public string City { get; set; } = null!;
    public short CountryId { get; set; }
}
