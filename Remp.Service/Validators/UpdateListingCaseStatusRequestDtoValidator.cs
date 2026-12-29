using FluentValidation;
using Remp.Service.DTOs;

namespace Remp.Service.Validators;

public class UpdateListingCaseStatusRequestDtoValidator : AbstractValidator<UpdateListingCaseStatusRequestDto>
{
    public UpdateListingCaseStatusRequestDtoValidator()
    {
        RuleFor(x => x.Status).IsInEnum();
    }
}
