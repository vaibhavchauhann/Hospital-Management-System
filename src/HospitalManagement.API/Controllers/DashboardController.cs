using HospitalManagement.Core.Enums;
using HospitalManagement.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "MedicalStaff")]
public class DashboardController : ControllerBase
{
    private readonly IUnitOfWork _uow;

    public DashboardController(IUnitOfWork uow) => _uow = uow;

    [HttpGet("stats")]
    public async Task<IActionResult> GetStatistics(CancellationToken ct)
    {
        var today = DateTime.UtcNow.Date;

        var stats = new
        {
            TotalPatients = await _uow.Patients.CountAsync(ct: ct),
            TotalDoctors = await _uow.Doctors.CountAsync(ct: ct),
            TodaysAppointments = await _uow.Appointments.CountAsync(
                a => a.AppointmentDate.Date == today, ct),
            PendingAppointments = await _uow.Appointments.CountAsync(
                a => a.Status == AppointmentStatus.Scheduled, ct),
            CompletedToday = await _uow.Appointments.CountAsync(
                a => a.Status == AppointmentStatus.Completed
                     && a.AppointmentDate.Date == today, ct),
            CancelledToday = await _uow.Appointments.CountAsync(
                a => a.Status == AppointmentStatus.Cancelled
                     && a.AppointmentDate.Date == today, ct),
        };

        return Ok(new { success = true, data = stats });
    }
}