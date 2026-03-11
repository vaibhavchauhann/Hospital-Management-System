using AutoMapper;
using HospitalManagement.Application.DTOs.Appointment;
using HospitalManagement.Application.DTOs.Common;
using HospitalManagement.Application.Exceptions;
using HospitalManagement.Application.Services.Interfaces;
using HospitalManagement.Core.Entities;
using HospitalManagement.Core.Enums;
using HospitalManagement.Core.Interfaces;

namespace HospitalManagement.Application.Services;

public class AppointmentService : IAppointmentService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public AppointmentService(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<ApiResponse<AppointmentResponseDto>> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var appt = await _uow.Appointments.GetAppointmentWithDetailsAsync(id, ct)
            ?? throw new NotFoundException(nameof(Appointment), id);
        return ApiResponse<AppointmentResponseDto>.Ok(_mapper.Map<AppointmentResponseDto>(appt));
    }

    public async Task<ApiResponse<PagedResult<AppointmentResponseDto>>> GetAllAsync(
        int page, int pageSize, CancellationToken ct = default)
    {
        var (items, total) = await _uow.Appointments.GetPagedAsync(
            page, pageSize, a => !a.IsDeleted,
            a => a.AppointmentDate, true, ct);

        return ApiResponse<PagedResult<AppointmentResponseDto>>.Ok(
            new PagedResult<AppointmentResponseDto>
            {
                Items = _mapper.Map<IReadOnlyList<AppointmentResponseDto>>(items),
                TotalCount = total,
                Page = page,
                PageSize = pageSize
            });
    }

    public async Task<ApiResponse<IReadOnlyList<AppointmentResponseDto>>> GetByPatientAsync(
        Guid patientId, CancellationToken ct = default)
    {
        var list = await _uow.Appointments.GetAppointmentsByPatientAsync(patientId, ct);
        return ApiResponse<IReadOnlyList<AppointmentResponseDto>>.Ok(
            _mapper.Map<IReadOnlyList<AppointmentResponseDto>>(list));
    }

    public async Task<ApiResponse<IReadOnlyList<AppointmentResponseDto>>> GetByDoctorAsync(
        Guid doctorId, DateTime? date, CancellationToken ct = default)
    {
        var list = await _uow.Appointments.GetAppointmentsByDoctorAsync(doctorId, date, ct);
        return ApiResponse<IReadOnlyList<AppointmentResponseDto>>.Ok(
            _mapper.Map<IReadOnlyList<AppointmentResponseDto>>(list));
    }

    public async Task<ApiResponse<AppointmentResponseDto>> CreateAsync(
        CreateAppointmentDto dto, CancellationToken ct = default)
    {
        if (!await _uow.Patients.ExistsAsync(p => p.Id == dto.PatientId && !p.IsDeleted, ct))
            throw new NotFoundException(nameof(Patient), dto.PatientId);

        var doctor = await _uow.Doctors.GetByIdAsync(dto.DoctorId, ct)
            ?? throw new NotFoundException(nameof(Doctor), dto.DoctorId);

        if (!doctor.IsAvailable)
            return ApiResponse<AppointmentResponseDto>.Fail("Doctor is not currently available");

        if (await _uow.Appointments.HasConflictAsync(dto.DoctorId, dto.AppointmentDate, dto.StartTime, dto.EndTime, ct: ct))
            return ApiResponse<AppointmentResponseDto>.Fail("Doctor has a scheduling conflict at the requested time");

        var appointment = _mapper.Map<Appointment>(dto);
        await _uow.Appointments.AddAsync(appointment, ct);
        await _uow.SaveChangesAsync(ct);

        var created = await _uow.Appointments.GetAppointmentWithDetailsAsync(appointment.Id, ct);
        return ApiResponse<AppointmentResponseDto>.Created(
            _mapper.Map<AppointmentResponseDto>(created!), "Appointment scheduled successfully");
    }

    public async Task<ApiResponse<AppointmentResponseDto>> UpdateAsync(
        Guid id, UpdateAppointmentDto dto, CancellationToken ct = default)
    {
        var appt = await _uow.Appointments.GetAppointmentWithDetailsAsync(id, ct)
            ?? throw new NotFoundException(nameof(Appointment), id);

        if (dto.Status.HasValue) appt.Status = dto.Status.Value;
        if (dto.Notes != null) appt.Notes = dto.Notes;
        if (dto.CancellationReason != null) appt.CancellationReason = dto.CancellationReason;

        if (dto.AppointmentDate.HasValue || dto.StartTime.HasValue || dto.EndTime.HasValue)
        {
            var date = dto.AppointmentDate ?? appt.AppointmentDate;
            var start = dto.StartTime ?? appt.StartTime;
            var end = dto.EndTime ?? appt.EndTime;

            if (await _uow.Appointments.HasConflictAsync(appt.DoctorId, date, start, end, appt.Id, ct))
                return ApiResponse<AppointmentResponseDto>.Fail("Scheduling conflict detected");

            appt.AppointmentDate = date;
            appt.StartTime = start;
            appt.EndTime = end;
        }

        appt.UpdatedAt = DateTime.UtcNow;
        await _uow.Appointments.UpdateAsync(appt, ct);
        await _uow.SaveChangesAsync(ct);

        return ApiResponse<AppointmentResponseDto>.Ok(
            _mapper.Map<AppointmentResponseDto>(appt), "Appointment updated successfully");
    }

    public async Task<ApiResponse<bool>> CancelAsync(Guid id, string reason, CancellationToken ct = default)
    {
        var appt = await _uow.Appointments.GetByIdAsync(id, ct)
            ?? throw new NotFoundException(nameof(Appointment), id);

        if (appt.Status == AppointmentStatus.Completed)
            return ApiResponse<bool>.Fail("Cannot cancel a completed appointment");

        appt.Status = AppointmentStatus.Cancelled;
        appt.CancellationReason = reason;
        appt.UpdatedAt = DateTime.UtcNow;

        await _uow.Appointments.UpdateAsync(appt, ct);
        await _uow.SaveChangesAsync(ct);

        return ApiResponse<bool>.Ok(true, "Appointment cancelled successfully");
    }
}