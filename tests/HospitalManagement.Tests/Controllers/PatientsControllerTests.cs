using FluentAssertions;
using HospitalManagement.API.Controllers;
using HospitalManagement.Application.DTOs.Common;
using HospitalManagement.Application.DTOs.Patient;
using HospitalManagement.Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace HospitalManagement.Tests.Controllers;

public class PatientsControllerTests
{
    private readonly Mock<IPatientService> _serviceMock;
    private readonly PatientsController _controller;

    public PatientsControllerTests()
    {
        _serviceMock = new Mock<IPatientService>();
        _controller = new PatientsController(_serviceMock.Object);
    }

    [Fact]
    public async Task GetAll_ReturnsOkWithPagedResult()
    {
        var pagedResult = new PagedResult<PatientResponseDto>
        {
            Items = new List<PatientResponseDto>(),
            TotalCount = 0,
            Page = 1,
            PageSize = 10
        };

        _serviceMock.Setup(s => s.GetAllAsync(1, 10, null, default))
            .ReturnsAsync(ApiResponse<PagedResult<PatientResponseDto>>.Ok(pagedResult));

        var result = await _controller.GetAll(ct: default);

        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.StatusCode.Should().Be(200);
    }

    [Fact]
    public async Task GetById_WhenExists_ReturnsPatient()
    {
        var id = Guid.NewGuid();
        var patient = new PatientResponseDto(
            id, "John", "Doe", "John Doe",
            DateTime.Today.AddYears(-30), 30, "Male", "APositive",
            "+123", "john@test.com", "Address",
            null, null, null, null, null, null,
            DateTime.UtcNow, 0, 0);

        _serviceMock.Setup(s => s.GetByIdAsync(id, default))
            .ReturnsAsync(ApiResponse<PatientResponseDto>.Ok(patient));

        var result = await _controller.GetById(id, default);

        var objResult = result.Should().BeOfType<ObjectResult>().Subject;
        objResult.StatusCode.Should().Be(200);
    }
}