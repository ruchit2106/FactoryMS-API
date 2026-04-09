using FluentValidation;
using FactoryMS.Application.DTOs.Furnace;

namespace FactoryMS.Application.Validators.Furnace;

public class CreateFurnaceValidator : AbstractValidator<CreateFurnaceDto>
{
    public CreateFurnaceValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Furnace name is required.")
            .MaximumLength(50).WithMessage("Furnace name cannot exceed 50 characters.");
    }
}
