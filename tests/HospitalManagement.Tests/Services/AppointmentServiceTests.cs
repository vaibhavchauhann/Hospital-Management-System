using AutoMapper;
using FluentAssertions;
using HospitalManagement.Application.DTOs.Appointment;
using HospitalManagement.Application.Mappings;
using HospitalManagement.Application.Services;
using HospitalManagement.Core.Entities;
using HospitalManagement.Core.Enums;
using HospitalManagement.Core.Interfaces;
using Moq;
using System.Linq.Expressions;

namespace HospitalManagement.Tests.Services;

public class AppointmentServiceTests
{
    private readonly Mock<IUnitOfWork> _uowMock;
    private readonly Mock<IAppointmentRepository> _apptRepoMock;
    private readonly Mock<IPatientRepository> _patientRepoMock;
    private readonly Mock<IDoctorRepository> _doctorRepoMock;
    private readonly IMapper _mapper;
    private readonly AppointmentService _sut;

    public AppointmentServiceTests()
    {
        _uowMock = new Mock<IUnitOfWork>();
        _apptRepoMock = new Mock<IAppointmentRepository>();
        _patientRepoMock = new Mock<IPatientRepository>();
        _doctorRepoMock = new Mock<IDoctorRepository>();

        _uowMock.Setup(u => u.Appointments).Returns(_apptRepoMock.Object);
        _uowMock.Setup(u => u.Patients).Returns(_patientRepoMock.Object);
        _uowMock.Setup(u => u.Doctors).Returns(_doctorRepoMock.Object);

        var config = new MapperConfiguration(c => c.AddProfile<MappingProfile>());
        _mapper = config.CreateMapper();

        _sut = new AppointmentService(_uowMock.Object, _mapper);
    }

    [Fact]
    public async Task Create_WithConflict_ReturnsFailure()
    {
        var dto = new CreateAppointmentDto(
            Guid.NewGuid(), Guid.NewGuid(),
            DateTime.Today.AddDays(1),
            new TimeOnly(10, 0), new TimeOnly(10, 30),
            "Checkup", null);

        _patientRepoMock.Setup(r => r.ExistsAsync(It.IsAny<Expression<Func<Patient, bool>>>(), default))
            .ReturnsAsync(true);
        _doctorRepoMock.Setup(r => r.GetByIdAsync(dto.DoctorId, default))
            .ReturnsAsync(new Doctor { Id = dto.DoctorId, IsAvailable = true });
        _apptRepoMock.Setup(r => r.HasConflictAsync(
            dto.DoctorId, dto.AppointmentDate, dto.StartTime, dto.EndTime, null, default))
            .ReturnsAsync(true);

        var result = await _sut.CreateAsync(dto);

        result.Success.Should().BeFalse();
        result.Message.Should().Contain("conflict");
    }

    [Fact]
    public async Task Cancel_CompletedAppointment_Fails()
    {
        var appt = new Appointment { Id = Guid.NewGuid(), Status = AppointmentStatus.Completed };
        _apptRepoMock.Setup(r => r.GetByIdAsync(appt.Id, default)).ReturnsAsync(appt);

        var result = await _sut.CancelAsync(appt.Id, "Changed plans");

        result.Success.Should().BeFalse();
        result.Message.Should().Contain("completed");
    }

    [Fact]
    public async Task Cancel_ScheduledAppointment_Succeeds()
    {
        var appt = new Appointment { Id = Guid.NewGuid(), Status = AppointmentStatus.Scheduled };
        _apptRepoMock.Setup(r => r.GetByIdAsync(appt.Id, default)).ReturnsAsync(appt);

        var result = await _sut.CancelAsync(appt.Id, "Not available");

        result.Success.Should().BeTrue();
        appt.Status.Should().Be(AppointmentStatus.Cancelled);
        appt.CancellationReason.Should().Be("Not available");
    }
}