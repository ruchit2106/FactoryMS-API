using FactoryMS.Domain.Entities;

namespace FactoryMS.Application.Interfaces.Services;

public interface IJwtService
{
    string GenerateToken(User user);
}
