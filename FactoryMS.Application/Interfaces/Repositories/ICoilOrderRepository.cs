using FactoryMS.Domain.Entities;
using FactoryMS.Domain.Enums;

namespace FactoryMS.Application.Interfaces.Repositories;

public interface ICoilOrderRepository : IBaseRepository<CoilOrder>
{
    Task<IEnumerable<CoilOrder>> GetByStatusAsync(CoilOrderStatus status);
    Task<IEnumerable<CoilOrder>> GetByCompanyAsync(int companyId);
    Task<IEnumerable<CoilOrder>> GetOverdueOrdersAsync();
    Task<IEnumerable<CoilOrder>> GetDispatchedTodayAsync();
    Task<IEnumerable<CoilOrder>> GetPendingOrdersForScheduleAsync();
    Task<CoilOrder?> GetWithDetailsAsync(int id);
}
