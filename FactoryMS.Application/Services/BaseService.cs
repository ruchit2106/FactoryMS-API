using FactoryMS.Domain.Entities;
using FactoryMS.Application.Interfaces.Repositories;

namespace FactoryMS.Application.Services;

public abstract class BaseService<TEntity, TRepository>
    where TEntity : BaseEntity
    where TRepository : IBaseRepository<TEntity>
{
    protected readonly TRepository Repository;

    protected BaseService(TRepository repository)
    {
        Repository = repository;
    }
}
