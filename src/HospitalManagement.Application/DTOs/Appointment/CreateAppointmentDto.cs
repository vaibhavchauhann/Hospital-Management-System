namespace HospitalManagement.Application.DTOs.Appointment;

public record CreateAppointmentDto(
    Guid PatientId,
    Guid DoctorId,
    DateTime AppointmentDate,
    TimeOnly StartTime,
    TimeOnly EndTime,
    string? Reason,
    string? Notes
);