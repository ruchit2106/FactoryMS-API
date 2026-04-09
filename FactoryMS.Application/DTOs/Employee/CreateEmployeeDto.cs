using FactoryMS.Domain.Enums;

namespace FactoryMS.Application.DTOs.Employee;

public class CreateEmployeeDto
{
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public ShiftType Shift { get; set; }
    public DateTime JoiningDate { get; set; }
    public decimal CurrentSalary { get; set; }
    public decimal OvertimeRatePerHour { get; set; }
}
