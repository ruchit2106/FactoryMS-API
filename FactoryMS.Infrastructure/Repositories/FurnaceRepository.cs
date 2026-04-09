using FactoryMS.Domain.Entities;
using FactoryMS.Domain.Enums;
using FactoryMS.Application.Interfaces.Repositories;
using FactoryMS.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FactoryMS.Infrastructure.Repositories;

public class FurnaceRepository : BaseRepository<Furnace>, IFurnaceRepository
{
    public FurnaceRepository(FactoryDbContext context) : base(context) { }

    public async Task<IEnumerable<Furnace>> GetAvailableFurnacesAsync() =>
        await DbSet.AsNoTracking()
            .Where(f => f.Status == FurnaceStatus.Available)
            .ToListAsync();

    public async Task<Furnace?> GetWithCurrentOrderAsync(int id) =>
        await DbSet
            .Include(f => f.CurrentOrder)
                .ThenInclude(o => o != null ? o.Company : null)
            .FirstOrDefaultAsync(f => f.Id == id);
}
