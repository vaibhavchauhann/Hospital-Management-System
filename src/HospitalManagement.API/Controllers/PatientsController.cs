using HospitalManagement.Application.DTOs.Patient;
using HospitalManagement.Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PatientsController : ControllerBase
{
    private readonly IPatientService _service;

    public PatientsController(IPatientService service) => _service = service;

    /// <summary>Get paginated patient list (Admin / Medical staff)</summary>
    [HttpGet]
    [Authorize(Policy = "MedicalStaff")]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? search = null,
        CancellationToken ct = default)
    {
        var result = await _service.GetAllAsync(page, pageSize, search, ct);
        return Ok(result);
    }

    /// <summary>Get patient by ID</summary>
    [HttpGet("{id:guid}")]
    [Authorize(Policy = "MedicalStaff")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await _service.GetByIdAsync(id, ct);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Create a new patient record</summary>
    [HttpPost]
    [Authorize(Policy = "MedicalStaff")]
    public async Task<IActionResult> Create(
        [FromBody] CreatePatientDto dto, CancellationToken ct)
    {
        var result = await _service.CreateAsync(dto, ct: ct);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Update an existing patient</summary>
    [HttpPut("{id:guid}")]
    [Authorize(Policy = "MedicalStaff")]
    public async Task<IActionResult> Update(
        Guid id, [FromBody] UpdatePatientDto dto, CancellationToken ct)
    {
        var result = await _service.UpdateAsync(id, dto, ct);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Soft-delete a patient (Admin only)</summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var result = await _service.DeleteAsync(id, ct);
        return StatusCode(result.StatusCode, result);
    }
}