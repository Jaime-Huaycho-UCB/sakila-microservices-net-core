using FluentValidation;
using MsCustomerRest.Modules.Country.Application.DTOs;

namespace MsCustomerRest.Modules.Country.Application.Validators;

public class CreateCountryValidator : AbstractValidator<CreateCountryDto>
{
    public CreateCountryValidator()
    {
        RuleFor(x => x.Country)
            .NotEmpty().WithMessage("country es requerido")
            .MaximumLength(50).WithMessage("country máximo 50 caracteres");
    }
}
