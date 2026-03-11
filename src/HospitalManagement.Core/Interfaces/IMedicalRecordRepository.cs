using HospitalManagement.Core.Entities;

namespace HospitalManagement.Core.Interfaces;

public interface IMedicalRecordRepository : IRepository<MedicalRecord>
{
    Task<MedicalRecord?> GetRecordWithDetailsAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<MedicalRecord>> GetRecordsByPatientAsync(Guid patientId, CancellationToken ct = default);
    Task<IReadOnlyList<MedicalRecord>> GetRecordsByDoctorAsync(Guid doctorId, CancellationToken ct = default);
}