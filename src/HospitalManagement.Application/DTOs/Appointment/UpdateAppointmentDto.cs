using HospitalManagement.Core.Enums;

namespace HospitalManagement.Application.DTOs.Appointment;

public record UpdateAppointmentDto(
    AppointmentStatus? Status,
    DateTime? AppointmentDate,
    TimeOnly? StartTime,
    TimeOnly? EndTime,
    string? Notes,
    string? CancellationReason
);