using MsCustomerRest.Modules.Address.Application.DTOs;

namespace MsCustomerRest.Modules.Address.Interfaces;

public interface IAddressService
{
    Task<IEnumerable<AddressResponseDto>> FindAll();
    Task<AddressResponseDto> FindOne(short id);
    Task<AddressResponseDto> Create(CreateAddressDto dto);
    Task<AddressResponseDto> Update(short id, UpdateAddressDto dto);
    Task Remove(short id);
}
