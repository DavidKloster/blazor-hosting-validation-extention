using FluentValidation;
using SharedKernel;

namespace ErrorProducingResourceServer.Domain.Validation;

public class ValueValidator : AbstractValidator<ValueModel>
{
    public ValueValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Name is required.");

        RuleFor(x => x.Age)
            .GreaterThan(0)
            .WithMessage("Age must be positive.");

        RuleFor(x => x.Balance)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Balance must be non-negative.");
    }
}
