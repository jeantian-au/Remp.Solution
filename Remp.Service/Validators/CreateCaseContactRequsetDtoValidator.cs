using FluentValidation;
using Remp.Service.DTOs;
namespace Remp.Service.Validators;

public class CreateCaseContactRequsetDtoValidator : AbstractValidator<CreateCaseContactRequestDto>
{
    public CreateCaseContactRequsetDtoValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(50);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(50);
        RuleFor(x => x.CompanyName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.PhoneNumber).NotEmpty()
            .Matches(@"^[0-9+\s()-]{6,20}$").WithMessage("Phone number is invalid.");
        RuleFor(x => x.ProfileUrl)
            .Must(url => Uri.TryCreate(url, UriKind.Absolute, out _))
            .WithMessage("Profile URL must be a valid URL.")
            .When(x => !string.IsNullOrWhiteSpace(x.ProfileUrl));
    }
}
