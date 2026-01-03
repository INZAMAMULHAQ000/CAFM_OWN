using AutoMapper;
using BCrypt.Net;
using CAFM.Application.Extensions;
using CAFM.Application.DTOs;
using CAFM.Application.Interfaces.Services;
using CAFM.Domain.Entities;
using Microsoft.Extensions.Options;

namespace CAFM.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserService _userService;
        private readonly ITenantContextService _tenantContextService;
        private readonly JwtSettings _jwtSettings;
        private readonly IMapper _mapper;

        public AuthService(
            IUserService userService, 
            ITenantContextService tenantContextService,
            IOptions<JwtSettings> jwtSettings,
            IMapper mapper)
        {
            _userService = userService;
            _tenantContextService = tenantContextService;
            _jwtSettings = jwtSettings.Value;
            _mapper = mapper;
        }

        public async Task<AuthResponseDto> LoginAsync(string username, string password)
        {
            var user = await _userService.GetUserByUsernameAsync(username);
            if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash) || !user.IsActive)
            {
                return new AuthResponseDto
                {
                    IsSuccess = false,
                    Message = "Invalid credentials"
                };
            }

            // Update last login
            user.LastLoginAt = DateTime.UtcNow;
            await _userService.UpdateUserPasswordAsync(user.Id, user.PasswordHash);

            var token = CAFM.API.Extensions.JwtUtils.GenerateAccessToken(user, _jwtSettings);
            var refreshToken = CAFM.API.Extensions.JwtUtils.GenerateRefreshToken();
            
            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays);
            
            // Update user with new refresh token
            await _userService.UpdateUserPasswordAsync(user.Id, user.PasswordHash);

            return new AuthResponseDto
            {
                IsSuccess = true,
                Message = "Login successful",
                AccessToken = token,
                RefreshToken = refreshToken,
                UserId = user.Id,
                Username = user.Username,
                Email = user.Email,
                Role = user.Role,
                TenantId = user.TenantId
            };
        }

        public async Task<AuthResponseDto> RefreshTokenAsync(string refreshToken)
        {
            var user = await _userService.GetUserByRefreshTokenAsync(refreshToken);
            if (user == null || user.RefreshTokenExpiryTime <= DateTime.UtcNow)
            {
                return new AuthResponseDto
                {
                    IsSuccess = false,
                    Message = "Invalid refresh token"
                };
            }

            var token = CAFM.API.Extensions.JwtUtils.GenerateAccessToken(user, _jwtSettings);
            var newRefreshToken = JwtUtils.GenerateRefreshToken();
            
            user.RefreshToken = newRefreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays);
            
            // Update user with new refresh token
            await _userService.UpdateUserPasswordAsync(user.Id, user.PasswordHash);

            return new AuthResponseDto
            {
                IsSuccess = true,
                Message = "Token refreshed",
                AccessToken = token,
                RefreshToken = newRefreshToken,
                UserId = user.Id,
                Username = user.Username,
                Email = user.Email,
                Role = user.Role,
                TenantId = user.TenantId
            };
        }

        public async Task<bool> RegisterUserAsync(RegisterUserDto registerUserDto)
        {
            var existingUser = await _userService.GetUserByUsernameAsync(registerUserDto.Username);
            if (existingUser != null)
            {
                return false; // User already exists
            }

            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(registerUserDto.Password);
            var newUserDto = new CreateUserDto
            {
                Username = registerUserDto.Username,
                Email = registerUserDto.Email,
                FirstName = registerUserDto.FirstName,
                LastName = registerUserDto.LastName,
                Password = hashedPassword,
                Role = registerUserDto.Role,
                TenantId = registerUserDto.TenantId,
                IsActive = true
            };

            var createdUser = await _userService.CreateUserAsync(newUserDto);
            return createdUser != null;
        }

        public async Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword)
        {
            var user = await _userService.GetUserByIdAsync(userId);
            if (user == null || !BCrypt.Net.BCrypt.Verify(currentPassword, user.PasswordHash))
            {
                return false;
            }

            var hashedNewPassword = BCrypt.Net.BCrypt.HashPassword(newPassword);
            return await _userService.UpdateUserPasswordAsync(userId, hashedNewPassword);
        }
    }
}