using HospitalManagement.Core.Entities;
using HospitalManagement.Core.Enums;

namespace HospitalManagement.Core.Interfaces;

public interface IAppointmentRepository : IRepository<Appointment>
{
    Task<Appointment?> GetAppointmentWithDetailsAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Appointment>> GetAppointmentsByPatientAsync(Guid patientId, CancellationToken ct = default);
    Task<IReadOnlyList<Appointment>> GetAppointmentsByDoctorAsync(Guid doctorId, DateTime? date = null, CancellationToken ct = default);
    Task<IReadOnlyList<Appointment>> GetAppointmentsByStatusAsync(AppointmentStatus status, CancellationToken ct = default);
    Task<bool> HasConflictAsync(Guid doctorId, DateTime date, TimeOnly startTime, TimeOnly endTime, Guid? excludeId = null, CancellationToken ct = default);
}