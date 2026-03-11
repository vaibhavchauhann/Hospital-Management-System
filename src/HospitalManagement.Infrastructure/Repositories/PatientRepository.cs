using HospitalManagement.Core.Entities;
using HospitalManagement.Core.Interfaces;
using HospitalManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.Infrastructure.Repositories;

public class PatientRepository : Repository<Patient>, IPatientRepository
{
    public PatientRepository(HospitalDbContext db) : base(db) { }

    public async Task<Patient?> GetPatientWithDetailsAsync(Guid id, CancellationToken ct = default) =>
        await _set
            .Include(p => p.Appointments).ThenInclude(a => a.Doctor)
            .Include(p => p.MedicalRecords)
            .FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task<IReadOnlyList<Patient>> SearchPatientsAsync(string searchTerm, CancellationToken ct = default)
    {
        var term = searchTerm.ToLower();
        return await _set.AsNoTracking()
            .Where(p => p.FirstName.ToLower().Contains(term) ||
                        p.LastName.ToLower().Contains(term) ||
                        p.Email.ToLower().Contains(term) ||
                        p.Phone.Contains(term))
            .OrderBy(p => p.LastName).ThenBy(p => p.FirstName)
            .ToListAsync(ct);
    }

    public async Task<Patient?> GetPatientByUserIdAsync(string userId, CancellationToken ct = default) =>
        await _set.FirstOrDefaultAsync(p => p.UserId == userId, ct);
}