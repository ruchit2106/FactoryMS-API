using FactoryMS.Domain.Entities;
using FactoryMS.Domain.Enums;

namespace FactoryMS.Application.Interfaces.Repositories;

public interface IEmployeeRepository : IBaseRepository<Employee>
{
    Task<IEnumerable<Employee>> GetByShiftAsync(ShiftType shift);
    Task<IEnumerable<Employee>> GetActiveEmployeesAsync();
    Task<bool> ExistsByPhoneAsync(string phone, int? excludeId = null);
}
