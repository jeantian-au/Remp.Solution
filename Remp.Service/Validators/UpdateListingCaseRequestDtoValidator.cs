using FluentValidation;
using Remp.Service.DTOs;

namespace Remp.Service.Validators;

public class UpdateListingCaseRequestDtoValidator : AbstractValidator<UpdateListingCaseRequestDto>
{
    public UpdateListingCaseRequestDtoValidator()
    {
        RuleFor(x => x.City).NotEmpty();
        RuleFor(x => x.Street).NotEmpty();
        RuleFor(x => x.State).NotEmpty();
        RuleFor(x => x.Title).NotEmpty().MaximumLength(255);
        RuleFor(x => x.Postcode).NotEmpty().Matches(@"^\d{4}$");
        RuleFor(x => x.Price).GreaterThanOrEqualTo(0);
        RuleFor(x => x.FloorArea).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Bedrooms).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Bathrooms).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Garages).GreaterThanOrEqualTo(0);
        RuleFor(x => x.PropertyType).IsInEnum();
        RuleFor(x => x.SaleCategory).IsInEnum();
    }
}
