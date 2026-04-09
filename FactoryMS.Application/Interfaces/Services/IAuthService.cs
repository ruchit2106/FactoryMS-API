using FactoryMS.Application.DTOs.Auth;

namespace FactoryMS.Application.Interfaces.Services;

public interface IAuthService
{
    Task<LoginResponseDto> LoginAsync(LoginRequestDto request);
}
