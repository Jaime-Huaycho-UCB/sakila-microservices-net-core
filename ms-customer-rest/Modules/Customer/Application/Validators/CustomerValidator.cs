using FluentValidation;
using MsCustomerRest.Modules.Customer.Application.DTOs;

namespace MsCustomerRest.Modules.Customer.Application.Validators;

public class CreateCustomerValidator : AbstractValidator<CreateCustomerDto>
{
    public CreateCustomerValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty().WithMessage("firstName es requerido").MaximumLength(45);
        RuleFor(x => x.LastName).NotEmpty().WithMessage("lastName es requerido").MaximumLength(45);
        RuleFor(x => x.Email).EmailAddress().When(x => x.Email != null).WithMessage("email no válido");
        RuleFor(x => x.AddressId).GreaterThan((short)0).WithMessage("addressId debe ser mayor a 0");
    }
}
