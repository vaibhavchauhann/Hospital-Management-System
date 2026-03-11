namespace HospitalManagement.Application.DTOs.Auth;

public record AuthResponseDto(
    string Token,
    string RefreshToken,
    DateTime Expiration,
    string UserId,
    string Email,
    string FullName,
    IList<string> Roles
);