using FactoryMS.Domain.Entities;

namespace FactoryMS.Application.Interfaces.Repositories;

public interface ICompanyRepository : IBaseRepository<Company>
{
    Task<bool> ExistsByNameAsync(string name);
}
