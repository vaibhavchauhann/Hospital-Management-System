using HospitalManagement.Application.DTOs.Appointment;
using HospitalManagement.Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AppointmentsController : ControllerBase
{
    private readonly IAppointmentService _service;

    public AppointmentsController(IAppointmentService service) => _service = service;

    [HttpGet]
    [Authorize(Policy = "MedicalStaff")]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var result = await _service.GetAllAsync(page, pageSize, ct);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await _service.GetByIdAsync(id, ct);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("patient/{patientId:guid}")]
    [Authorize(Policy = "MedicalStaff")]
    public async Task<IActionResult> GetByPatient(Guid patientId, CancellationToken ct)
    {
        var result = await _service.GetByPatientAsync(patientId, ct);
        return Ok(result);
    }

    [HttpGet("doctor/{doctorId:guid}")]
    [Authorize(Policy = "DoctorOrAdmin")]
    public async Task<IActionResult> GetByDoctor(
        Guid doctorId, [FromQuery] DateTime? date, CancellationToken ct)
    {
        var result = await _service.GetByDoctorAsync(doctorId, date, ct);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateAppointmentDto dto, CancellationToken ct)
    {
        var result = await _service.CreateAsync(dto, ct);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = "DoctorOrAdmin")]
    public async Task<IActionResult> Update(
        Guid id, [FromBody] UpdateAppointmentDto dto, CancellationToken ct)
    {
        var result = await _service.UpdateAsync(id, dto, ct);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPatch("{id:guid}/cancel")]
    public async Task<IActionResult> Cancel(
        Guid id, [FromBody] CancelRequest req, CancellationToken ct)
    {
        var result = await _service.CancelAsync(id, req.Reason, ct);
        return StatusCode(result.StatusCode, result);
    }
}

public record CancelRequest(string Reason);