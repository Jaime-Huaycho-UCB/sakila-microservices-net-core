namespace MsCustomerRest.Modules.Customer.Application.DTOs;

public class CreateCustomerDto
{
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string? Email { get; set; }
    public short AddressId { get; set; }
    public bool Active { get; set; } = true;
}
