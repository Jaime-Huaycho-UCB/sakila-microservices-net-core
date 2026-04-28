namespace MsCustomerRest.Modules.Address.Application.DTOs;

public class UpdateAddressDto
{
    public string? Address { get; set; }
    public string? Address2 { get; set; }
    public string? District { get; set; }
    public short? CityId { get; set; }
    public string? PostalCode { get; set; }
    public string? Phone { get; set; }
}
