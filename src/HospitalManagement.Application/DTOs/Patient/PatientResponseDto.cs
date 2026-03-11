namespace HospitalManagement.Application.DTOs.Patient;

public record PatientResponseDto(
    Guid Id,
    string FirstName,
    string LastName,
    string FullName,
    DateTime DateOfBirth,
    int Age,
    string Gender,
    string BloodType,
    string Phone,
    string Email,
    string Address,
    string? EmergencyContactName,
    string? EmergencyContactPhone,
    string? InsuranceNumber,
    string? InsuranceProvider,
    string? Allergies,
    string? MedicalNotes,
    DateTime CreatedAt,
    int TotalAppointments,
    int TotalRecords
);