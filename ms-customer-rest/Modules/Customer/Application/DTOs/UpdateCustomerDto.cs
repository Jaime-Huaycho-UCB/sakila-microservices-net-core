namespace MsCustomerRest.Modules.Customer.Application.DTOs;

public class UpdateCustomerDto
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Email { get; set; }
    public short? AddressId { get; set; }
    public bool? Active { get; set; }
}
