using FluentValidation;
using FactoryMS.Application.DTOs.Employee;

namespace FactoryMS.Application.Validators.Employee;

public class UpdateEmployeePayrollValidator : AbstractValidator<UpdateEmployeePayrollDto>
{
    public UpdateEmployeePayrollValidator()
    {
        RuleFor(x => x.OvertimeHours)
            .GreaterThanOrEqualTo(0).WithMessage("Overtime hours cannot be negative.");

        RuleFor(x => x.AbsentDays)
            .GreaterThanOrEqualTo(0).WithMessage("Absent days cannot be negative.")
            .LessThanOrEqualTo(31).WithMessage("Absent days cannot exceed 31.");
    }
}
