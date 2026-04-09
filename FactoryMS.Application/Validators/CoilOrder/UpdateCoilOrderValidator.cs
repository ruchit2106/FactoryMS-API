using FluentValidation;
using FactoryMS.Application.DTOs.CoilOrder;

namespace FactoryMS.Application.Validators.CoilOrder;

public class UpdateCoilOrderValidator : AbstractValidator<UpdateCoilOrderDto>
{
    public UpdateCoilOrderValidator()
    {
        RuleFor(x => x.CompanyId)
            .GreaterThan(0).WithMessage("A valid company must be selected.");

        RuleFor(x => x.Weight)
            .GreaterThan(0).WithMessage("Weight must be greater than 0 kg.");

        RuleFor(x => x.ExpectedDispatchDate)
            .NotEmpty().WithMessage("Expected dispatch date is required.");
    }
}
