using HospitalManagement.Application.DTOs.Common;
using HospitalManagement.Application.DTOs.Patient;

namespace HospitalManagement.Application.Services.Interfaces;

public interface IPatientService
{
    Task<ApiResponse<PatientResponseDto>> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<ApiResponse<PagedResult<PatientResponseDto>>> GetAllAsync(int page, int pageSize, string? search = null, CancellationToken ct = default);
    Task<ApiResponse<PatientResponseDto>> CreateAsync(CreatePatientDto dto, string? userId = null, CancellationToken ct = default);
    Task<ApiResponse<PatientResponseDto>> UpdateAsync(Guid id, UpdatePatientDto dto, CancellationToken ct = default);
    Task<ApiResponse<bool>> DeleteAsync(Guid id, CancellationToken ct = default);
}