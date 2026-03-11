using HospitalManagement.Core.Enums;

namespace HospitalManagement.Application.DTOs.Doctor;

public record CreateDoctorDto(
    string FirstName,
    string LastName,
    string Specialization,
    string LicenseNumber,
    string Phone,
    string Email,
    Gender Gender,
    int YearsOfExperience,
    decimal ConsultationFee,
    Guid DepartmentId,
    TimeOnly? WorkStartTime,
    TimeOnly? WorkEndTime,
    string? Bio
);