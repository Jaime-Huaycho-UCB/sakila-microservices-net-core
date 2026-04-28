using MsCustomerRest.Modules.Customer.Application.DTOs;

namespace MsCustomerRest.Modules.Customer.Interfaces;

public interface ICustomerService
{
    Task<IEnumerable<CustomerResponseDto>> FindAll();
    Task<CustomerResponseDto> FindOne(short id);
    Task<CustomerResponseDto> Create(CreateCustomerDto dto);
    Task<CustomerResponseDto> Update(short id, UpdateCustomerDto dto);
    Task Remove(short id);
}
