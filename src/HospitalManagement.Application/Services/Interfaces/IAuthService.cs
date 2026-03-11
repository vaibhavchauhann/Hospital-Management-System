using HospitalManagement.Application.DTOs.Auth;
using HospitalManagement.Application.DTOs.Common;

namespace HospitalManagement.Application.Services.Interfaces;

public interface IAuthService
{
    Task<ApiResponse<AuthResponseDto>> LoginAsync(LoginDto dto);
    Task<ApiResponse<AuthResponseDto>> RegisterAsync(RegisterDto dto);
    Task<ApiResponse<AuthResponseDto>> RefreshTokenAsync(string token, string refreshToken);
    Task<ApiResponse<bool>> RevokeTokenAsync(string userId);
}