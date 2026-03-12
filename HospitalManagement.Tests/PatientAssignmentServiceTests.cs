namespace HospitalManagement.Tests;

public class PatientAssignmentServiceTests
{
    private readonly Mock<IPatientRepository> _patientRepoMock = new();
    private readonly Mock<IDepartmentRepository> _departmentRepoMock = new();
    private readonly Mock<IPatientAssignmentRepository> _assignmentRepoMock = new();
    private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();
    private readonly PatientAssignmentService _service;

    public PatientAssignmentServiceTests()
    {
        _service = new PatientAssignmentService(
            _patientRepoMock.Object,
            _departmentRepoMock.Object,
            _assignmentRepoMock.Object,
            _unitOfWorkMock.Object);
    }
    
    private void SetupValidPatient(string admissionNumber, int id = 10)
    {
        var patient = new Patient { Id = id, PatientName = "Test, Max", AdmissionNumber = admissionNumber };
        _patientRepoMock
            .Setup(r => r.GetByAdmissionNumberAsync(admissionNumber))
            .ReturnsAsync(patient);
    }

    private void SetupValidDepartment(string shortName = "CHIR", int id = 2)
    {
        var department = new Department { Id = id, ShortName = shortName, LongName = "Chirurgie" };
        _departmentRepoMock
            .Setup(r => r.GetByShortNameAsync(shortName))
            .ReturnsAsync(department);
    }
    
    [Fact]
    public async Task TransferPatient_WhenActiveAssignmentExists_ClosesItAndCreatesNew()
    {
        // Arrange
        SetupValidPatient("88783/1", id: 10);
        SetupValidDepartment("NEU", id: 1);
        SetupValidDepartment("CHIR", id: 2);

        var previousAssignment = new PatientAssignment
        {
            Id = 1, PatientId = 10, DepartmentId = 1,
            AssignedDate = DateTime.UtcNow.AddDays(-5)
        };
        
        _assignmentRepoMock
            .Setup(r => r.DischargeAsync(10, 1))
            .Callback(() => previousAssignment.DischargedAt = DateTime.UtcNow)
            .ReturnsAsync(previousAssignment);

        var dto = new TransferPatientDto(AdmissionNumber: "88783/1", FromDepartmentShortName: "NEU", ToDepartmentShortName: "CHIR");

        // Act
        await _service.TransferPatientAsync(dto);

        // Assert
        previousAssignment.DischargedAt.Should().NotBeNull();
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(default), Times.Once);
    }

    [Fact]
    public async Task TransferPatient_WhenNoActiveAssignment_ThrowsNotFoundException()
    {
        // Arrange
        SetupValidPatient("88783/1", id: 10);
        SetupValidDepartment("NEU", id: 1);
        SetupValidDepartment("KARD", id: 3);

        _assignmentRepoMock
            .Setup(r => r.DischargeAsync(10, 1))
            .ReturnsAsync((PatientAssignment?)null);

        var dto = new TransferPatientDto(AdmissionNumber: "88783/1", FromDepartmentShortName: "NEU", ToDepartmentShortName: "KARD");

        // Act & Assert
        await _service.Invoking(s => s.TransferPatientAsync(dto))
            .Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task TransferPatient_WhenDbThrows_PropagatesException()
    {
        // Arrange
        SetupValidPatient("88783/1", id: 10);
        SetupValidDepartment("NEU", id: 1);
        SetupValidDepartment("CHIR", id: 2);

        _assignmentRepoMock
            .Setup(r => r.DischargeAsync(10, 1))
            .ThrowsAsync(new Exception("DB error"));

        var dto = new TransferPatientDto(AdmissionNumber: "88783/1", FromDepartmentShortName: "NEU", ToDepartmentShortName: "CHIR");

        // Act & Assert
        await _service.Invoking(s => s.TransferPatientAsync(dto))
            .Should().ThrowAsync<Exception>();
    }

    [Fact]
    public async Task TransferPatient_ReturnsNewAssignmentDto()
    {
        // Arrange
        SetupValidPatient("12345/1", id: 5);
        SetupValidDepartment("KARD", id: 3);
        SetupValidDepartment("NEU", id: 7);

        _assignmentRepoMock
            .Setup(r => r.DischargeAsync(5, 3))
            .ReturnsAsync(new PatientAssignment { PatientId = 5, DepartmentId = 3, DischargedAt = DateTime.UtcNow });

        var dto = new TransferPatientDto(AdmissionNumber: "12345/1", FromDepartmentShortName: "KARD", ToDepartmentShortName: "NEU");

        // Act
        var result = await _service.TransferPatientAsync(dto);

        // Assert
        result.PatientId.Should().Be(5);
        result.DepartmentId.Should().Be(7);
        result.DischargedAt.Should().BeNull();
    }

    [Fact]
    public async Task TransferPatient_WhenPatientDoesNotExist_ThrowsNotFoundException()
    {
        // Arrange
        _patientRepoMock
            .Setup(r => r.GetByAdmissionNumberAsync("99999/1"))
            .ReturnsAsync((Patient?)null);

        var dto = new TransferPatientDto(AdmissionNumber: "99999/1", FromDepartmentShortName: "NEU", ToDepartmentShortName: "CHIR");

        // Act & Assert
        await _service.Invoking(s => s.TransferPatientAsync(dto))
            .Should().ThrowAsync<NotFoundException>()
            .WithMessage("*99999/1*");
    }

    [Fact]
    public async Task TransferPatient_WhenDepartmentDoesNotExist_ThrowsNotFoundException()
    {
        // Arrange
        SetupValidPatient("88783/1", id: 10);
        SetupValidDepartment("NEU", id: 1);

        _departmentRepoMock
            .Setup(r => r.GetByShortNameAsync("FAKE"))
            .ReturnsAsync((Department?)null);

        var dto = new TransferPatientDto(AdmissionNumber: "88783/1", FromDepartmentShortName: "NEU", ToDepartmentShortName: "FAKE");

        // Act & Assert
        await _service.Invoking(s => s.TransferPatientAsync(dto))
            .Should().ThrowAsync<NotFoundException>()
            .WithMessage("*FAKE*");
    }
}
