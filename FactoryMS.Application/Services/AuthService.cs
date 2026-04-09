using FactoryMS.Application.DTOs.Auth;
using FactoryMS.Application.Interfaces.Services;
using FactoryMS.Application.Interfaces.Repositories;
using Microsoft.Extensions.Configuration;

namespace FactoryMS.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtService _jwtService;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IConfiguration _configuration;

    public AuthService(IUserRepository userRepository, IJwtService jwtService, IPasswordHasher passwordHasher, IConfiguration configuration)
    {
        _userRepository = userRepository;
        _jwtService = jwtService;
        _passwordHasher = passwordHasher;
        _configuration = configuration;
    }

    public async Task<LoginResponseDto> LoginAsync(LoginRequestDto request)
    {
        var user = await _userRepository.GetByEmailAsync(request.Email)
            ?? throw new UnauthorizedAccessException("Invalid email or password.");

        if (!_passwordHasher.Verify(request.Password, user.PasswordHash))
            throw new UnauthorizedAccessException("Invalid email or password.");

        var expiryMinutes = int.Parse(_configuration["JwtSettings:ExpiryInMinutes"]!);
        var token = _jwtService.GenerateToken(user);

        return new LoginResponseDto
        {
            Token = token,
            OwnerName = user.Name,
            ExpiresAt = DateTime.UtcNow.AddMinutes(expiryMinutes)
        };
    }
}
