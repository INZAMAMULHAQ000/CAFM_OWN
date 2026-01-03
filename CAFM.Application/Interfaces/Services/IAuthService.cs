using CAFM.Application.DTOs;

namespace CAFM.Application.Interfaces.Services
{
    public interface IAuthService
    {
        Task<AuthResponseDto> LoginAsync(string username, string password);
        Task<AuthResponseDto> RefreshTokenAsync(string refreshToken);
        Task<bool> RegisterUserAsync(RegisterUserDto registerUserDto);
        Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword);
    }
}