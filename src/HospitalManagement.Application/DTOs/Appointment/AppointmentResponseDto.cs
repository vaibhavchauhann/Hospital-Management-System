namespace HospitalManagement.Application.DTOs.Appointment;

public record AppointmentResponseDto(
    Guid Id,
    DateTime AppointmentDate,
    TimeOnly StartTime,
    TimeOnly EndTime,
    string Status,
    string? Reason,
    string? Notes,
    string? CancellationReason,
    Guid PatientId,
    string PatientName,
    Guid DoctorId,
    string DoctorName,
    string DoctorSpecialization,
    DateTime CreatedAt
);