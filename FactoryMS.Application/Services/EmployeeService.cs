using AutoMapper;
using FactoryMS.Application.DTOs.Employee;
using FactoryMS.Application.Interfaces.Repositories;
using FactoryMS.Application.Interfaces.Services;
using FactoryMS.Domain.Entities;
using FactoryMS.Domain.Enums;
using Microsoft.Extensions.Configuration;

namespace FactoryMS.Application.Services;

public class EmployeeService : BaseService<Employee, IEmployeeRepository>, IEmployeeService
{
    private readonly IMapper _mapper;
    private readonly int _workingDaysPerMonth;

    public EmployeeService(IEmployeeRepository repository, IMapper mapper, IConfiguration configuration)
        : base(repository)
    {
        _mapper = mapper;
        _workingDaysPerMonth = int.Parse(configuration["SalarySettings:WorkingDaysPerMonth"]!);
    }

    public async Task<IEnumerable<EmployeeResponseDto>> GetAllAsync(ShiftType? shift = null)
    {
        var employees = shift.HasValue
            ? await Repository.GetByShiftAsync(shift.Value)
            : await Repository.GetAllAsync();

        return employees.Select(MapWithSalary);
    }

    public async Task<EmployeeResponseDto> GetByIdAsync(int id)
    {
        var employee = await Repository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Employee with ID {id} not found.");
        return MapWithSalary(employee);
    }

    public async Task<EmployeeResponseDto> CreateAsync(CreateEmployeeDto dto)
    {
        if (await Repository.ExistsByPhoneAsync(dto.Phone))
            throw new InvalidOperationException($"An employee with phone '{dto.Phone}' already exists.");

        var employee = new Employee
        {
            Name = dto.Name,
            Phone = dto.Phone,
            Shift = dto.Shift,
            JoiningDate = dto.JoiningDate,
            Status = EmployeeStatus.Active,
            CurrentSalary = dto.CurrentSalary,
            OvertimeRatePerHour = dto.OvertimeRatePerHour,
            OvertimeHours = 0,
            AbsentDays = 0
        };

        await Repository.AddAsync(employee);
        await Repository.SaveChangesAsync();
        return MapWithSalary(employee);
    }

    public async Task<EmployeeResponseDto> UpdateAsync(int id, UpdateEmployeeDto dto)
    {
        var employee = await Repository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Employee with ID {id} not found.");

        if (await Repository.ExistsByPhoneAsync(dto.Phone, excludeId: id))
            throw new InvalidOperationException($"Another employee with phone '{dto.Phone}' already exists.");

        employee.Name = dto.Name;
        employee.Phone = dto.Phone;
        employee.Shift = dto.Shift;
        employee.Status = dto.Status;
        employee.CurrentSalary = dto.CurrentSalary;
        employee.OvertimeRatePerHour = dto.OvertimeRatePerHour;
        employee.UpdatedAt = DateTime.UtcNow;

        Repository.Update(employee);
        await Repository.SaveChangesAsync();
        return MapWithSalary(employee);
    }

    public async Task<EmployeeResponseDto> UpdatePayrollAsync(int id, UpdateEmployeePayrollDto dto)
    {
        var employee = await Repository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Employee with ID {id} not found.");

        employee.OvertimeHours = dto.OvertimeHours;
        employee.AbsentDays = dto.AbsentDays;
        employee.UpdatedAt = DateTime.UtcNow;

        Repository.Update(employee);
        await Repository.SaveChangesAsync();
        return MapWithSalary(employee);
    }

    public async Task DeleteAsync(int id)
    {
        var employee = await Repository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Employee with ID {id} not found.");
        Repository.Delete(employee);
        await Repository.SaveChangesAsync();
    }

    private EmployeeResponseDto MapWithSalary(Employee employee)
    {
        var dto = _mapper.Map<EmployeeResponseDto>(employee);

        var dailyRate        = employee.CurrentSalary / _workingDaysPerMonth;
        var absentDeduction  = dailyRate * employee.AbsentDays;
        var overtimePay      = employee.OvertimeRatePerHour * employee.OvertimeHours;

        dto.DailyRate       = Math.Round(dailyRate, 2);
        dto.AbsentDeduction = Math.Round(absentDeduction, 2);
        dto.OvertimePay     = Math.Round(overtimePay, 2);
        dto.MonthlyPayable  = Math.Round(employee.CurrentSalary - absentDeduction + overtimePay, 2);

        return dto;
    }
}
