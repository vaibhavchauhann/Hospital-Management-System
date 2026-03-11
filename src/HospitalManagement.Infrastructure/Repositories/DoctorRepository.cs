using HospitalManagement.Core.Entities;
using HospitalManagement.Core.Enums;
using HospitalManagement.Core.Interfaces;
using HospitalManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.Infrastructure.Repositories;

public class DoctorRepository : Repository<Doctor>, IDoctorRepository
{
    public DoctorRepository(HospitalDbContext db) : base(db) { }

    public async Task<Doctor?> GetDoctorWithDetailsAsync(Guid id, CancellationToken ct = default) =>
        await _set
            .Include(d => d.Department)
            .Include(d => d.Appointments.Where(a => !a.IsDeleted))
            .FirstOrDefaultAsync(d => d.Id == id, ct);

    public async Task<IReadOnlyList<Doctor>> GetDoctorsBySpecializationAsync(
        string specialization, CancellationToken ct = default) =>
        await _set.AsNoTracking()
            .Include(d => d.Department)
            .Where(d => d.Specialization.ToLower().Contains(specialization.ToLower()))
            .ToListAsync(ct);

    public async Task<IReadOnlyList<Doctor>> GetDoctorsByDepartmentAsync(
        Guid departmentId, CancellationToken ct = default) =>
        await _set.AsNoTracking()
            .Include(d => d.Department)
            .Where(d => d.DepartmentId == departmentId)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<Doctor>> GetAvailableDoctorsAsync(
        DateTime date, TimeOnly time, CancellationToken ct = default) =>
        await _set.AsNoTracking()
            .Include(d => d.Department)
            .Where(d => d.IsAvailable
                && d.WorkStartTime <= time
                && d.WorkEndTime >= time
                && !d.Appointments.Any(a =>
                    a.AppointmentDate.Date == date.Date
                    && a.StartTime <= time && a.EndTime >= time
                    && a.Status != AppointmentStatus.Cancelled))
            .ToListAsync(ct);
}