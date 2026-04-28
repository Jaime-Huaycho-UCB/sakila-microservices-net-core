using FluentValidation;
using MsCustomerRest.Modules.Address.Application.DTOs;

namespace MsCustomerRest.Modules.Address.Application.Validators;

public class CreateAddressValidator : AbstractValidator<CreateAddressDto>
{
    public CreateAddressValidator()
    {
        RuleFor(x => x.Address).NotEmpty().WithMessage("address es requerido").MaximumLength(100);
        RuleFor(x => x.District).NotEmpty().WithMessage("district es requerido").MaximumLength(50);
        RuleFor(x => x.CityId).GreaterThan((short)0).WithMessage("cityId debe ser mayor a 0");
        RuleFor(x => x.Phone).NotEmpty().WithMessage("phone es requerido").MaximumLength(20);
    }
}
