using FactoryMS.Domain.Enums;

namespace FactoryMS.Domain.Entities;

public class Employee : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public ShiftType Shift { get; set; }
    public DateTime JoiningDate { get; set; }
    public EmployeeStatus Status { get; set; } = EmployeeStatus.Active;

    public decimal CurrentSalary { get; set; }
    public decimal OvertimeRatePerHour { get; set; }
    public decimal OvertimeHours { get; set; }
    public int AbsentDays { get; set; }
}
