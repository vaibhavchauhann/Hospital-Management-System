using HospitalManagement.Core.Entities;
using HospitalManagement.Core.Interfaces;
using HospitalManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.Infrastructure.Repositories;

public class MedicalRecordRepository : Repository<MedicalRecord>, IMedicalRecordRepository
{
    public MedicalRecordRepository(HospitalDbContext db) : base(db) { }

    public async Task<MedicalRecord?> GetRecordWithDetailsAsync(Guid id, CancellationToken ct = default) =>
        await _set
            .Include(r => r.Patient)
            .Include(r => r.Doctor)
            .Include(r => r.Prescriptions)
            .FirstOrDefaultAsync(r => r.Id == id, ct);

    public async Task<IReadOnlyList<MedicalRecord>> GetRecordsByPatientAsync(
        Guid patientId, CancellationToken ct = default) =>
        await _set.AsNoTracking()
            .Include(r => r.Doctor)
            .Include(r => r.Prescriptions)
            .Where(r => r.PatientId == patientId)
            .OrderByDescending(r => r.RecordDate)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<MedicalRecord>> GetRecordsByDoctorAsync(
        Guid doctorId, CancellationToken ct = default) =>
        await _set.AsNoTracking()
            .Include(r => r.Patient)
            .Include(r => r.Prescriptions)
            .Where(r => r.DoctorId == doctorId)
            .OrderByDescending(r => r.RecordDate)
            .ToListAsync(ct);
}