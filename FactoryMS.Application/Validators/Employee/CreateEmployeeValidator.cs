using FluentValidation;
using FactoryMS.Application.DTOs.Employee;
using FactoryMS.Domain.Enums;

namespace FactoryMS.Application.Validators.Employee;

public class CreateEmployeeValidator : AbstractValidator<CreateEmployeeDto>
{
    public CreateEmployeeValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Employee name is required.")
            .MaximumLength(100);

        RuleFor(x => x.Phone)
            .NotEmpty().WithMessage("Phone number is required.")
            .Matches(@"^\d{10}$").WithMessage("Phone must be a valid 10-digit number.");

        RuleFor(x => x.Shift)
            .IsInEnum().WithMessage("Invalid shift.");

        RuleFor(x => x.JoiningDate)
            .NotEmpty().WithMessage("Joining date is required.")
            .LessThanOrEqualTo(DateTime.Today).WithMessage("Joining date cannot be in the future.");

        RuleFor(x => x.CurrentSalary)
            .GreaterThan(0).WithMessage("Salary must be greater than 0.");

        RuleFor(x => x.OvertimeRatePerHour)
            .GreaterThanOrEqualTo(0).WithMessage("Overtime rate cannot be negative.");
    }
}
