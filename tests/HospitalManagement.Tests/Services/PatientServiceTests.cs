using AutoMapper;
using FluentAssertions;
using HospitalManagement.Application.DTOs.Patient;
using HospitalManagement.Application.Exceptions;
using HospitalManagement.Application.Mappings;
using HospitalManagement.Application.Services;
using HospitalManagement.Core.Entities;
using HospitalManagement.Core.Enums;
using HospitalManagement.Core.Interfaces;
using Moq;
using System.Linq.Expressions;

namespace HospitalManagement.Tests.Services;

public class PatientServiceTests
{
    private readonly Mock<IUnitOfWork> _uowMock;
    private readonly Mock<IPatientRepository> _patientRepoMock;
    private readonly IMapper _mapper;
    private readonly PatientService _sut;

    public PatientServiceTests()
    {
        _uowMock = new Mock<IUnitOfWork>();
        _patientRepoMock = new Mock<IPatientRepository>();
        _uowMock.Setup(u => u.Patients).Returns(_patientRepoMock.Object);

        var config = new MapperConfiguration(c => c.AddProfile<MappingProfile>());
        _mapper = config.CreateMapper();

        _sut = new PatientService(_uowMock.Object, _mapper);
    }

    [Fact]
    public async Task GetById_WhenPatientExists_ReturnsPatient()
    {
        var patient = new Patient
        {
            Id = Guid.NewGuid(),
            FirstName = "John",
            LastName = "Doe",
            DateOfBirth = new DateTime(1990, 5, 15),
            Gender = Gender.Male,
            Phone = "+1234567890",
            Email = "john@example.com",
            Address = "123 Main St"
        };

        _patientRepoMock.Setup(r => r.GetPatientWithDetailsAsync(patient.Id, default))
            .ReturnsAsync(patient);

        var result = await _sut.GetByIdAsync(patient.Id);

        result.Should().NotBeNull();
        result.Success.Should().BeTrue();
        result.Data!.FullName.Should().Be("John Doe");
        result.Data.Email.Should().Be("john@example.com");
    }

    [Fact]
    public async Task GetById_WhenNotFound_ThrowsNotFoundException()
    {
        var id = Guid.NewGuid();
        _patientRepoMock.Setup(r => r.GetPatientWithDetailsAsync(id, default))
            .ReturnsAsync((Patient?)null);

        await Assert.ThrowsAsync<NotFoundException>(() => _sut.GetByIdAsync(id));
    }

    [Fact]
    public async Task Create_WithValidData_ReturnsCreatedPatient()
    {
        var dto = new CreatePatientDto(
            "Jane", "Smith", new DateTime(1985, 3, 20),
            Gender.Female, BloodType.APositive,
            "+0987654321", "jane@example.com", "456 Oak Ave",
            null, null, null, null, null, null);

        _patientRepoMock.Setup(r => r.ExistsAsync(It.IsAny<Expression<Func<Patient, bool>>>(), default))
            .ReturnsAsync(false);
        _patientRepoMock.Setup(r => r.AddAsync(It.IsAny<Patient>(), default))
            .ReturnsAsync((Patient p, CancellationToken _) => p);
        _uowMock.Setup(u => u.SaveChangesAsync(default)).ReturnsAsync(1);

        var result = await _sut.CreateAsync(dto);

        result.Success.Should().BeTrue();
        result.StatusCode.Should().Be(201);
        result.Data!.FirstName.Should().Be("Jane");
        _patientRepoMock.Verify(r => r.AddAsync(It.IsAny<Patient>(), default), Times.Once);
    }

    [Fact]
    public async Task Create_WithDuplicateEmail_ReturnsConflict()
    {
        var dto = new CreatePatientDto(
            "Dup", "User", DateTime.Today.AddYears(-30),
            Gender.Male, BloodType.Unknown,
            "+111", "existing@example.com", "Address",
            null, null, null, null, null, null);

        _patientRepoMock.Setup(r => r.ExistsAsync(It.IsAny<Expression<Func<Patient, bool>>>(), default))
            .ReturnsAsync(true);

        var result = await _sut.CreateAsync(dto);

        result.Success.Should().BeFalse();
        result.StatusCode.Should().Be(409);
    }

    [Fact]
    public async Task Delete_SoftDeletesPatient()
    {
        var patient = new Patient
        {
            Id = Guid.NewGuid(),
            FirstName = "Delete",
            LastName = "Me",
            IsDeleted = false
        };

        _patientRepoMock.Setup(r => r.GetByIdAsync(patient.Id, default))
            .ReturnsAsync(patient);

        var result = await _sut.DeleteAsync(patient.Id);

        result.Success.Should().BeTrue();
        patient.IsDeleted.Should().BeTrue();
        _uowMock.Verify(u => u.SaveChangesAsync(default), Times.Once);
    }
}