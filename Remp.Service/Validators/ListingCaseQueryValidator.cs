using Remp.Service.DTOs;
using FluentValidation;

namespace Remp.Service.Validators;

public class ListingCaseQueryValidator : AbstractValidator<ListingCaseQuery>
{
    public ListingCaseQueryValidator()
    {
        Include(new PaginationQueryValidator());
        RuleFor(x => x.Status).IsInEnum().When(x => x.Status.HasValue);
        RuleFor(x => x.PropertyType).IsInEnum().When(x => x.PropertyType.HasValue);
    }
}