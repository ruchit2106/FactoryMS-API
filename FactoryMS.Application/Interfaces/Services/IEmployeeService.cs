using FactoryMS.Application.DTOs.Employee;
using FactoryMS.Domain.Enums;

namespace FactoryMS.Application.Interfaces.Services;

public interface IEmployeeService
{
    Task<IEnumerable<EmployeeResponseDto>> GetAllAsync(ShiftType? shift = null);
    Task<EmployeeResponseDto> GetByIdAsync(int id);
    Task<EmployeeResponseDto> CreateAsync(CreateEmployeeDto dto);
    Task<EmployeeResponseDto> UpdateAsync(int id, UpdateEmployeeDto dto);
    Task<EmployeeResponseDto> UpdatePayrollAsync(int id, UpdateEmployeePayrollDto dto);
    Task DeleteAsync(int id);
}
