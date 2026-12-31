using FluentValidation;
using Remp.Service.DTOs;

namespace Remp.Service.Validators;

public class CreateAgentRequestDtoValidator : AbstractValidator<CreateAgentRequestDto>
{
    public CreateAgentRequestDtoValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.FirstName).NotEmpty();
        RuleFor(x => x.LastName).NotEmpty();
        RuleFor(x => x.CompanyName).NotEmpty();
    }
}
