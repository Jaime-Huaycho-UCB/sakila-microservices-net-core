using AddressEntity = MsCustomerRest.Domain.Address;
using MsCustomerRest.Modules.City.Application.DTOs;

namespace MsCustomerRest.Modules.Address.Application.DTOs;

public class AddressResponseDto
{
    public short Id { get; set; }
    public string Address { get; set; } = null!;
    public string? Address2 { get; set; }
    public string District { get; set; } = null!;
    public short CityId { get; set; }
    public CityResponseDto? City { get; set; }
    public string? PostalCode { get; set; }
    public string Phone { get; set; } = null!;
    public DateTime LastUpdate { get; set; }

    public AddressResponseDto() { }
    public AddressResponseDto(AddressEntity a)
    {
        Id = a.Id; Address = a.Street; Address2 = a.Street2; District = a.District;
        CityId = a.CityId; PostalCode = a.PostalCode; Phone = a.Phone; LastUpdate = a.LastUpdate;
        if (a.City != null) City = new CityResponseDto(a.City);
    }
}
