using HospitalManagement.Core.Entities;
using HospitalManagement.Core.Enums;
using HospitalManagement.Core.Interfaces;
using HospitalManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.Infrastructure.Repositories;

public class AppointmentRepository : Repository<Appointment>, IAppointmentRepository
{
    public AppointmentRepository(HospitalDbContext db) : base(db) { }

    public async Task<Appointment?> GetAppointmentWithDetailsAsync(Guid id, CancellationToken ct = default) =>
        await _set
            .Include(a => a.Patient)
            .Include(a => a.Doctor).ThenInclude(d => d.Department)
            .FirstOrDefaultAsync(a => a.Id == id, ct);

    public async Task<IReadOnlyList<Appointment>> GetAppointmentsByPatientAsync(
        Guid patientId, CancellationToken ct = default) =>
        await _set.AsNoTracking()
            .Include(a => a.Doctor)
            .Where(a => a.PatientId == patientId)
            .OrderByDescending(a => a.AppointmentDate)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<Appointment>> GetAppointmentsByDoctorAsync(
        Guid doctorId, DateTime? date = null, CancellationToken ct = default)
    {
        var query = _set.AsNoTracking()
            .Include(a => a.Patient)
            .Where(a => a.DoctorId == doctorId);

        if (date.HasValue)
            query = query.Where(a => a.AppointmentDate.Date == date.Value.Date);

        return await query.OrderBy(a => a.StartTime).ToListAsync(ct);
    }

    public async Task<IReadOnlyList<Appointment>> GetAppointmentsByStatusAsync(
        AppointmentStatus status, CancellationToken ct = default) =>
        await _set.AsNoTracking()
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .Where(a => a.Status == status)
            .OrderByDescending(a => a.AppointmentDate)
            .ToListAsync(ct);

    public async Task<bool> HasConflictAsync(
        Guid doctorId, DateTime date, TimeOnly startTime, TimeOnly endTime,
        Guid? excludeId = null, CancellationToken ct = default)
    {
        var query = _set.Where(a =>
            a.DoctorId == doctorId
            && a.AppointmentDate.Date == date.Date
            && a.Status != AppointmentStatus.Cancelled
            && a.StartTime < endTime
            && a.EndTime > startTime);

        if (excludeId.HasValue)
            query = query.Where(a => a.Id != excludeId.Value);

        return await query.AnyAsync(ct);
    }
}