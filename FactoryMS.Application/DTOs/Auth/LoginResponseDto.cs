namespace FactoryMS.Application.DTOs.Auth;

public class LoginResponseDto
{
    public string Token { get; set; } = string.Empty;
    public string OwnerName { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
}
