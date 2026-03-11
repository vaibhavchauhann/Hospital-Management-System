using HospitalManagement.Application.DTOs.Common;
using HospitalManagement.Core.Entities;

namespace HospitalManagement.Application.Services.Interfaces;

public interface IMedicalRecordService
{
    Task<ApiResponse<MedicalRecord>> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<ApiResponse<IReadOnlyList<MedicalRecord>>> GetByPatientAsync(Guid patientId, CancellationToken ct = default);
}