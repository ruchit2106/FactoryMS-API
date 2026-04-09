using FactoryMS.Domain.Entities;
using FactoryMS.Domain.Enums;
using FactoryMS.Application.Interfaces.Repositories;
using FactoryMS.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FactoryMS.Infrastructure.Repositories;

public class EmployeeRepository : BaseRepository<Employee>, IEmployeeRepository
{
    public EmployeeRepository(FactoryDbContext context) : base(context) { }

    public async Task<IEnumerable<Employee>> GetByShiftAsync(ShiftType shift) =>
        await DbSet.AsNoTracking().Where(e => e.Shift == shift).ToListAsync();

    public async Task<IEnumerable<Employee>> GetActiveEmployeesAsync() =>
        await DbSet.AsNoTracking().Where(e => e.Status == EmployeeStatus.Active).ToListAsync();

    public async Task<bool> ExistsByPhoneAsync(string phone, int? excludeId = null) =>
        await DbSet.AnyAsync(e => e.Phone == phone && (!excludeId.HasValue || e.Id != excludeId.Value));
}
