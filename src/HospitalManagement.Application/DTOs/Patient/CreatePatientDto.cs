using HospitalManagement.Core.Enums;

namespace HospitalManagement.Application.DTOs.Patient;

public record CreatePatientDto(
    string FirstName,
    string LastName,
    DateTime DateOfBirth,
    Gender Gender,
    BloodType BloodType,
    string Phone,
    string Email,
    string Address,
    string? EmergencyContactName,
    string? EmergencyContactPhone,
    string? InsuranceNumber,
    string? InsuranceProvider,
    string? Allergies,
    string? MedicalNotes
);