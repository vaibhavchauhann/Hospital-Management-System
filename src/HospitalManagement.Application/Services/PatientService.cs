using AutoMapper;
using HospitalManagement.Application.DTOs.Common;
using HospitalManagement.Application.DTOs.Patient;
using HospitalManagement.Application.Exceptions;
using HospitalManagement.Application.Services.Interfaces;
using HospitalManagement.Core.Entities;
using HospitalManagement.Core.Interfaces;

namespace HospitalManagement.Application.Services;

public class PatientService : IPatientService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public PatientService(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<ApiResponse<PatientResponseDto>> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var patient = await _uow.Patients.GetPatientWithDetailsAsync(id, ct)
            ?? throw new NotFoundException(nameof(Patient), id);

        return ApiResponse<PatientResponseDto>.Ok(_mapper.Map<PatientResponseDto>(patient));
    }

    public async Task<ApiResponse<PagedResult<PatientResponseDto>>> GetAllAsync(
        int page, int pageSize, string? search = null, CancellationToken ct = default)
    {
        IReadOnlyList<Patient> patients;
        int total;

        if (!string.IsNullOrWhiteSpace(search))
        {
            var all = await _uow.Patients.SearchPatientsAsync(search, ct);
            total = all.Count;
            patients = all.Skip((page - 1) * pageSize).Take(pageSize).ToList();
        }
        else
        {
            (patients, total) = await _uow.Patients.GetPagedAsync(
                page, pageSize, p => !p.IsDeleted,
                orderBy: p => p.CreatedAt, descending: true, ct: ct);
        }

        var result = new PagedResult<PatientResponseDto>
        {
            Items = _mapper.Map<IReadOnlyList<PatientResponseDto>>(patients),
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        };

        return ApiResponse<PagedResult<PatientResponseDto>>.Ok(result);
    }

    public async Task<ApiResponse<PatientResponseDto>> CreateAsync(
        CreatePatientDto dto, string? userId = null, CancellationToken ct = default)
    {
        var exists = await _uow.Patients.ExistsAsync(p => p.Email == dto.Email && !p.IsDeleted, ct);
        if (exists)
            return ApiResponse<PatientResponseDto>.Fail("Patient with this email already exists", 409);

        var patient = _mapper.Map<Patient>(dto);
        patient.UserId = userId;

        await _uow.Patients.AddAsync(patient, ct);
        await _uow.SaveChangesAsync(ct);

        var response = _mapper.Map<PatientResponseDto>(patient);
        return ApiResponse<PatientResponseDto>.Created(response, "Patient created successfully");
    }

    public async Task<ApiResponse<PatientResponseDto>> UpdateAsync(
        Guid id, UpdatePatientDto dto, CancellationToken ct = default)
    {
        var patient = await _uow.Patients.GetByIdAsync(id, ct)
            ?? throw new NotFoundException(nameof(Patient), id);

        if (dto.FirstName != null) patient.FirstName = dto.FirstName;
        if (dto.LastName != null) patient.LastName = dto.LastName;
        if (dto.Phone != null) patient.Phone = dto.Phone;
        if (dto.Email != null) patient.Email = dto.Email;
        if (dto.Address != null) patient.Address = dto.Address;
        if (dto.EmergencyContactName != null) patient.EmergencyContactName = dto.EmergencyContactName;
        if (dto.EmergencyContactPhone != null) patient.EmergencyContactPhone = dto.EmergencyContactPhone;
        if (dto.InsuranceNumber != null) patient.InsuranceNumber = dto.InsuranceNumber;
        if (dto.InsuranceProvider != null) patient.InsuranceProvider = dto.InsuranceProvider;
        if (dto.Allergies != null) patient.Allergies = dto.Allergies;
        if (dto.MedicalNotes != null) patient.MedicalNotes = dto.MedicalNotes;

        patient.UpdatedAt = DateTime.UtcNow;

        await _uow.Patients.UpdateAsync(patient, ct);
        await _uow.SaveChangesAsync(ct);

        return ApiResponse<PatientResponseDto>.Ok(_mapper.Map<PatientResponseDto>(patient), "Patient updated");
    }

    public async Task<ApiResponse<bool>> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var patient = await _uow.Patients.GetByIdAsync(id, ct)
            ?? throw new NotFoundException(nameof(Patient), id);

        patient.IsDeleted = true;
        patient.UpdatedAt = DateTime.UtcNow;
        await _uow.Patients.UpdateAsync(patient, ct);
        await _uow.SaveChangesAsync(ct);

        return ApiResponse<bool>.Ok(true, "Patient deleted successfully");
    }
}