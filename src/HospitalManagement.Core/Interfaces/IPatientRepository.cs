using HospitalManagement.Core.Entities;

namespace HospitalManagement.Core.Interfaces;

public interface IPatientRepository : IRepository<Patient>
{
    Task<Patient?> GetPatientWithDetailsAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Patient>> SearchPatientsAsync(string searchTerm, CancellationToken ct = default);
    Task<Patient?> GetPatientByUserIdAsync(string userId, CancellationToken ct = default);
}