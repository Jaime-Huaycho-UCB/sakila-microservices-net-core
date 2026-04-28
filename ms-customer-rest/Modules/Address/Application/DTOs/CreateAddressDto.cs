namespace MsCustomerRest.Modules.Address.Application.DTOs;

public class CreateAddressDto
{
    public string Address { get; set; } = null!;
    public string? Address2 { get; set; }
    public string District { get; set; } = null!;
    public short CityId { get; set; }
    public string? PostalCode { get; set; }
    public string Phone { get; set; } = null!;
}
