namespace FactoryMS.Application.DTOs.Employee;

public class EmployeeResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Shift { get; set; } = string.Empty;
    public DateTime JoiningDate { get; set; }
    public string Status { get; set; } = string.Empty;

    public decimal CurrentSalary { get; set; }
    public decimal OvertimeRatePerHour { get; set; }
    public decimal OvertimeHours { get; set; }
    public int AbsentDays { get; set; }

    public decimal DailyRate { get; set; }
    public decimal AbsentDeduction { get; set; }
    public decimal OvertimePay { get; set; }
    public decimal MonthlyPayable { get; set; }
}
