using HospitalManagement.Application.DTOs.Common;
using HospitalManagement.Application.DTOs.Doctor;

namespace HospitalManagement.Application.Services.Interfaces;

public interface IDoctorService
{
    Task<ApiResponse<DoctorResponseDto>> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<ApiResponse<PagedResult<DoctorResponseDto>>> GetAllAsync(int page, int pageSize, string? specialization = null, CancellationToken ct = default);
    Task<ApiResponse<DoctorResponseDto>> CreateAsync(CreateDoctorDto dto, CancellationToken ct = default);
    Task<ApiResponse<bool>> DeleteAsync(Guid id, CancellationToken ct = default);
    Task<ApiResponse<IReadOnlyList<DoctorResponseDto>>> GetAvailableAsync(DateTime date, TimeOnly time, CancellationToken ct = default);
}