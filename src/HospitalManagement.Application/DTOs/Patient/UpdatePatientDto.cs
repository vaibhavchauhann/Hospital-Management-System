namespace HospitalManagement.Application.DTOs.Patient;

public record UpdatePatientDto(
    string? FirstName,
    string? LastName,
    string? Phone,
    string? Email,
    string? Address,
    string? EmergencyContactName,
    string? EmergencyContactPhone,
    string? InsuranceNumber,
    string? InsuranceProvider,
    string? Allergies,
    string? MedicalNotes
);