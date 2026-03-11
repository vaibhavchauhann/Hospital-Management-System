using AutoMapper;
using HospitalManagement.Application.DTOs.Common;
using HospitalManagement.Application.DTOs.Doctor;
using HospitalManagement.Application.Exceptions;
using HospitalManagement.Application.Services.Interfaces;
using HospitalManagement.Core.Entities;
using HospitalManagement.Core.Interfaces;

namespace HospitalManagement.Application.Services;

public class DoctorService : IDoctorService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public DoctorService(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<ApiResponse<DoctorResponseDto>> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var doctor = await _uow.Doctors.GetDoctorWithDetailsAsync(id, ct)
            ?? throw new NotFoundException(nameof(Doctor), id);

        return ApiResponse<DoctorResponseDto>.Ok(_mapper.Map<DoctorResponseDto>(doctor));
    }

    public async Task<ApiResponse<PagedResult<DoctorResponseDto>>> GetAllAsync(
        int page, int pageSize, string? specialization = null, CancellationToken ct = default)
    {
        IReadOnlyList<Doctor> doctors;
        int total;

        if (!string.IsNullOrWhiteSpace(specialization))
        {
            var all = await _uow.Doctors.GetDoctorsBySpecializationAsync(specialization, ct);
            total = all.Count;
            doctors = all.Skip((page - 1) * pageSize).Take(pageSize).ToList();
        }
        else
        {
            (doctors, total) = await _uow.Doctors.GetPagedAsync(
                page, pageSize, d => !d.IsDeleted,
                orderBy: d => d.CreatedAt, descending: true, ct: ct);
        }

        var result = new PagedResult<DoctorResponseDto>
        {
            Items = _mapper.Map<IReadOnlyList<DoctorResponseDto>>(doctors),
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        };

        return ApiResponse<PagedResult<DoctorResponseDto>>.Ok(result);
    }

    public async Task<ApiResponse<DoctorResponseDto>> CreateAsync(CreateDoctorDto dto, CancellationToken ct = default)
    {
        var exists = await _uow.Doctors.ExistsAsync(d => d.LicenseNumber == dto.LicenseNumber && !d.IsDeleted, ct);
        if (exists)
            return ApiResponse<DoctorResponseDto>.Fail("Doctor with this license number already exists", 409);

        var doctor = _mapper.Map<Doctor>(dto);
        if (dto.WorkStartTime.HasValue) doctor.WorkStartTime = dto.WorkStartTime.Value;
        if (dto.WorkEndTime.HasValue) doctor.WorkEndTime = dto.WorkEndTime.Value;

        await _uow.Doctors.AddAsync(doctor, ct);
        await _uow.SaveChangesAsync(ct);

        var created = await _uow.Doctors.GetDoctorWithDetailsAsync(doctor.Id, ct);
        return ApiResponse<DoctorResponseDto>.Created(_mapper.Map<DoctorResponseDto>(created!), "Doctor created successfully");
    }

    public async Task<ApiResponse<bool>> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var doctor = await _uow.Doctors.GetByIdAsync(id, ct)
            ?? throw new NotFoundException(nameof(Doctor), id);

        doctor.IsDeleted = true;
        doctor.UpdatedAt = DateTime.UtcNow;
        await _uow.Doctors.UpdateAsync(doctor, ct);
        await _uow.SaveChangesAsync(ct);

        return ApiResponse<bool>.Ok(true, "Doctor removed successfully");
    }

    public async Task<ApiResponse<IReadOnlyList<DoctorResponseDto>>> GetAvailableAsync(
        DateTime date, TimeOnly time, CancellationToken ct = default)
    {
        var doctors = await _uow.Doctors.GetAvailableDoctorsAsync(date, time, ct);
        return ApiResponse<IReadOnlyList<DoctorResponseDto>>.Ok(_mapper.Map<IReadOnlyList<DoctorResponseDto>>(doctors));
    }
}