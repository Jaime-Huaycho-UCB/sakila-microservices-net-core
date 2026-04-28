using FluentValidation;
using MsCustomerRest.Modules.City.Application.DTOs;

namespace MsCustomerRest.Modules.City.Application.Validators;

public class CreateCityValidator : AbstractValidator<CreateCityDto>
{
    public CreateCityValidator()
    {
        RuleFor(x => x.City).NotEmpty().WithMessage("city es requerido").MaximumLength(50);
        RuleFor(x => x.CountryId).GreaterThan((short)0).WithMessage("countryId debe ser mayor a 0");
    }
}
