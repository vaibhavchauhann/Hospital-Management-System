using HospitalManagement.Core.Entities;

namespace HospitalManagement.Core.Interfaces;

public interface IDoctorRepository : IRepository<Doctor>
{
    Task<Doctor?> GetDoctorWithDetailsAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Doctor>> GetDoctorsBySpecializationAsync(string specialization, CancellationToken ct = default);
    Task<IReadOnlyList<Doctor>> GetDoctorsByDepartmentAsync(Guid departmentId, CancellationToken ct = default);
    Task<IReadOnlyList<Doctor>> GetAvailableDoctorsAsync(DateTime date, TimeOnly time, CancellationToken ct = default);
}