using CustomerEntity = MsCustomerRest.Domain.Customer;
using MsCustomerRest.Modules.Address.Application.DTOs;

namespace MsCustomerRest.Modules.Customer.Application.DTOs;

public class CustomerResponseDto
{
    public short Id { get; set; }
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string? Email { get; set; }
    public short AddressId { get; set; }
    public AddressResponseDto? Address { get; set; }
    public bool Active { get; set; }
    public DateTime CreateDate { get; set; }
    public DateTime LastUpdate { get; set; }

    public CustomerResponseDto() { }
    public CustomerResponseDto(CustomerEntity c)
    {
        Id = c.Id; FirstName = c.FirstName; LastName = c.LastName; Email = c.Email;
        AddressId = c.AddressId; Active = c.Active; CreateDate = c.CreateDate; LastUpdate = c.LastUpdate;
        if (c.Address != null) Address = new AddressResponseDto(c.Address);
    }
}
