using FactoryMS.Domain.Entities;
using FactoryMS.Application.Interfaces.Repositories;
using FactoryMS.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FactoryMS.Infrastructure.Repositories;

public class UserRepository : BaseRepository<User>, IUserRepository
{
    public UserRepository(FactoryDbContext context) : base(context) { }

    public async Task<User?> GetByEmailAsync(string email) =>
        await DbSet.FirstOrDefaultAsync(u => u.Email == email);
}
