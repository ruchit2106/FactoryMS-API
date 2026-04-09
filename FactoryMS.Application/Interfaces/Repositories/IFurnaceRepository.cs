using FactoryMS.Domain.Entities;

namespace FactoryMS.Application.Interfaces.Repositories;

public interface IFurnaceRepository : IBaseRepository<Furnace>
{
    Task<IEnumerable<Furnace>> GetAvailableFurnacesAsync();
    Task<Furnace?> GetWithCurrentOrderAsync(int id);
}
