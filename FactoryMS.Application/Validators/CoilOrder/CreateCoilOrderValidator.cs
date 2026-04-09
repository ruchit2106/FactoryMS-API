using FluentValidation;
using FactoryMS.Application.DTOs.CoilOrder;

namespace FactoryMS.Application.Validators.CoilOrder;

public class CreateCoilOrderValidator : AbstractValidator<CreateCoilOrderDto>
{
    public CreateCoilOrderValidator()
    {
        RuleFor(x => x.CompanyId)
            .GreaterThan(0).WithMessage("A valid company must be selected.");

        RuleFor(x => x.Weight)
            .GreaterThan(0).WithMessage("Weight must be greater than 0 kg.");

        RuleFor(x => x.OrderDate)
            .NotEmpty().WithMessage("Order date is required.");

        RuleFor(x => x.ExpectedDispatchDate)
            .NotEmpty().WithMessage("Expected dispatch date is required.")
            .GreaterThan(x => x.OrderDate).WithMessage("Expected dispatch date must be after order date.");
    }
}
