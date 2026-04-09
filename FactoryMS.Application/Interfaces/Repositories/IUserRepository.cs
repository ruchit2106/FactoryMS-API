using FactoryMS.Domain.Entities;

namespace FactoryMS.Application.Interfaces.Repositories;

public interface IUserRepository : IBaseRepository<User>
{
    Task<User?> GetByEmailAsync(string email);
}
