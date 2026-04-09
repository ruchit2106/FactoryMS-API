using FactoryMS.Domain.Entities;
using FactoryMS.Domain.Enums;
using FactoryMS.Application.Interfaces.Repositories;
using FactoryMS.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FactoryMS.Infrastructure.Repositories;

public class CoilOrderRepository : BaseRepository<CoilOrder>, ICoilOrderRepository
{
    public CoilOrderRepository(FactoryDbContext context) : base(context) { }

    public new async Task<IEnumerable<CoilOrder>> GetAllAsync() =>
        await DbSet.AsNoTracking()
            .Include(o => o.Company)
            .Include(o => o.Furnace)
            .ToListAsync();

    public async Task<IEnumerable<CoilOrder>> GetByStatusAsync(CoilOrderStatus status) =>
        await DbSet.AsNoTracking()
            .Include(o => o.Company)
            .Include(o => o.Furnace)
            .Where(o => o.Status == status)
            .ToListAsync();

    public async Task<IEnumerable<CoilOrder>> GetByCompanyAsync(int companyId) =>
        await DbSet.AsNoTracking()
            .Include(o => o.Company)
            .Include(o => o.Furnace)
            .Where(o => o.CompanyId == companyId)
            .ToListAsync();

    public async Task<IEnumerable<CoilOrder>> GetOverdueOrdersAsync() =>
        await DbSet.AsNoTracking()
            .Include(o => o.Company)
            .Where(o => o.Status != CoilOrderStatus.Dispatched &&
                        o.ExpectedDispatchDate.Date < DateTime.Today)
            .ToListAsync();

    public async Task<IEnumerable<CoilOrder>> GetDispatchedTodayAsync() =>
        await DbSet.AsNoTracking()
            .Where(o => o.Status == CoilOrderStatus.Dispatched &&
                        o.UpdatedAt.Date == DateTime.Today)
            .ToListAsync();

    public async Task<IEnumerable<CoilOrder>> GetPendingOrdersForScheduleAsync() =>
        await DbSet.AsNoTracking()
            .Include(o => o.Company)
            .Where(o => o.Status == CoilOrderStatus.Received)
            .ToListAsync();

    public async Task<CoilOrder?> GetWithDetailsAsync(int id) =>
        await DbSet
            .Include(o => o.Company)
            .Include(o => o.Furnace)
            .FirstOrDefaultAsync(o => o.Id == id);
}
