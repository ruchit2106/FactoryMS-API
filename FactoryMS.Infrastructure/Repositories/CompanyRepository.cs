using FactoryMS.Domain.Entities;
using FactoryMS.Application.Interfaces.Repositories;
using FactoryMS.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FactoryMS.Infrastructure.Repositories;

public class CompanyRepository : BaseRepository<Company>, ICompanyRepository
{
    public CompanyRepository(FactoryDbContext context) : base(context) { }

    public async Task<bool> ExistsByNameAsync(string name) =>
        await DbSet.AnyAsync(c => c.Name == name);
}
