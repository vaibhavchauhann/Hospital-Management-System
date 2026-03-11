using AutoMapper;
using HospitalManagement.Application.DTOs.Appointment;
using HospitalManagement.Application.DTOs.Doctor;
using HospitalManagement.Application.DTOs.Patient;
using HospitalManagement.Core.Entities;

namespace HospitalManagement.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Patient mappings
        CreateMap<CreatePatientDto, Patient>();
        CreateMap<Patient, PatientResponseDto>()
            .ForMember(d => d.Age, o => o.MapFrom(s =>
                DateTime.Today.Year - s.DateOfBirth.Year -
                (DateTime.Today.DayOfYear < s.DateOfBirth.DayOfYear ? 1 : 0)))
            .ForMember(d => d.Gender, o => o.MapFrom(s => s.Gender.ToString()))
            .ForMember(d => d.BloodType, o => o.MapFrom(s => s.BloodType.ToString()))
            .ForMember(d => d.TotalAppointments, o => o.MapFrom(s => s.Appointments.Count))
            .ForMember(d => d.TotalRecords, o => o.MapFrom(s => s.MedicalRecords.Count));

        // Doctor mappings
        CreateMap<CreateDoctorDto, Doctor>();
        CreateMap<Doctor, DoctorResponseDto>()
            .ForMember(d => d.Gender, o => o.MapFrom(s => s.Gender.ToString()))
            .ForMember(d => d.DepartmentName, o => o.MapFrom(s => s.Department.Name))
            .ForMember(d => d.TotalAppointments, o => o.MapFrom(s => s.Appointments.Count));

        // Appointment mappings
        CreateMap<CreateAppointmentDto, Appointment>();
        CreateMap<Appointment, AppointmentResponseDto>()
            .ForMember(d => d.Status, o => o.MapFrom(s => s.Status.ToString()))
            .ForMember(d => d.PatientName, o => o.MapFrom(s => s.Patient.FullName))
            .ForMember(d => d.DoctorName, o => o.MapFrom(s => s.Doctor.FullName))
            .ForMember(d => d.DoctorSpecialization, o => o.MapFrom(s => s.Doctor.Specialization));
    }
}