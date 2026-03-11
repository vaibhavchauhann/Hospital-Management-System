namespace HospitalManagement.Application.DTOs.Doctor;

public record DoctorResponseDto(
    Guid Id,
    string FirstName,
    string LastName,
    string FullName,
    string Specialization,
    string LicenseNumber,
    string Phone,
    string Email,
    string Gender,
    int YearsOfExperience,
    decimal ConsultationFee,
    bool IsAvailable,
    string DepartmentName,
    Guid DepartmentId,
    TimeOnly WorkStartTime,
    TimeOnly WorkEndTime,
    string? Bio,
    int TotalAppointments
);