using HospitalManagement.Application.DTOs.Appointment;
using HospitalManagement.Application.DTOs.Common;

namespace HospitalManagement.Application.Services.Interfaces;

public interface IAppointmentService
{
    Task<ApiResponse<AppointmentResponseDto>> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<ApiResponse<PagedResult<AppointmentResponseDto>>> GetAllAsync(int page, int pageSize, CancellationToken ct = default);
    Task<ApiResponse<IReadOnlyList<AppointmentResponseDto>>> GetByPatientAsync(Guid patientId, CancellationToken ct = default);
    Task<ApiResponse<IReadOnlyList<AppointmentResponseDto>>> GetByDoctorAsync(Guid doctorId, DateTime? date = null, CancellationToken ct = default);
    Task<ApiResponse<AppointmentResponseDto>> CreateAsync(CreateAppointmentDto dto, CancellationToken ct = default);
    Task<ApiResponse<AppointmentResponseDto>> UpdateAsync(Guid id, UpdateAppointmentDto dto, CancellationToken ct = default);
    Task<ApiResponse<bool>> CancelAsync(Guid id, string reason, CancellationToken ct = default);
}