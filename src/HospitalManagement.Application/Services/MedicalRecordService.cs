using HospitalManagement.Application.DTOs.Common;
using HospitalManagement.Application.Exceptions;
using HospitalManagement.Application.Services.Interfaces;
using HospitalManagement.Core.Entities;
using HospitalManagement.Core.Interfaces;

namespace HospitalManagement.Application.Services;

public class MedicalRecordService : IMedicalRecordService
{
    private readonly IUnitOfWork _uow;

    public MedicalRecordService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<ApiResponse<MedicalRecord>> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var record = await _uow.MedicalRecords.GetRecordWithDetailsAsync(id, ct)
            ?? throw new NotFoundException(nameof(MedicalRecord), id);
        return ApiResponse<MedicalRecord>.Ok(record);
    }

    public async Task<ApiResponse<IReadOnlyList<MedicalRecord>>> GetByPatientAsync(
        Guid patientId, CancellationToken ct = default)
    {
        var records = await _uow.MedicalRecords.GetRecordsByPatientAsync(patientId, ct);
        return ApiResponse<IReadOnlyList<MedicalRecord>>.Ok(records);
    }
}