using Microsoft.Win32;
using Models.DTOs;

namespace Interfaces.IServices
{
    public interface IAuthService
    {
        Task<Result<string>> RegisterAsync(Register registerDto);
        Task<Result<AuthResponse>> LoginAsync(Login loginDto);
        Task<Result> SignOut(string userId);
        Task<Result<AuthResponse>> RefreshTokenAsync(string refreshToken);
    }
}