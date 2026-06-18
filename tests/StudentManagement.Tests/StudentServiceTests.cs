using FluentValidation;
using Moq;
using StudentManagement.Application.Interfaces;
using StudentManagement.Application.Services;
using StudentManagement.Application.Validators;
using StudentManagement.Domain.Entities;

namespace StudentManagement.Tests;

public class StudentServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IStudentRepository> _studentRepoMock;
    private readonly StudentValidator _validator;
    private readonly StudentService _sut;

    public StudentServiceTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _studentRepoMock = new Mock<IStudentRepository>();
        _validator = new StudentValidator();

        _unitOfWorkMock.Setup(u => u.Students).Returns(_studentRepoMock.Object);
        _unitOfWorkMock.Setup(u => u.SaveChangesAsync()).Returns(Task.CompletedTask);

        _sut = new StudentService(_unitOfWorkMock.Object, _validator);
    }

    // ── Happy Path ────────────────────────────────────────────────────────────

    [Fact]
    public async Task AddAsync_ValidStudent_AddsAndSaves()
    {
        var student = new Student("Alice", "alice@example.com", 90);

        await _sut.AddAsync(student);

        _studentRepoMock.Verify(r => r.AddAsync(student), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllStudents()
    {
        var list = new List<Student>
        {
            new("Alice", "alice@example.com", 85),
            new("Bob",   "bob@example.com",   72)
        };
        _studentRepoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(list);

        var result = await _sut.GetAllAsync();

        Assert.Equal(2, result.Count());
    }

    [Fact]
    public async Task GetByIdAsync_ExistingId_ReturnsStudent()
    {
        var student = new Student("Alice", "alice@example.com", 88);
        _studentRepoMock.Setup(r => r.GetByIdAsync(student.Id)).ReturnsAsync(student);

        var result = await _sut.GetByIdAsync(student.Id);

        Assert.NotNull(result);
        Assert.Equal(student.Id, result.Id);
    }

    [Fact]
    public async Task UpdateGradeAsync_ExistingStudent_UpdatesGrade()
    {
        var student = new Student("Alice", "alice@example.com", 50);
        _studentRepoMock.Setup(r => r.GetByIdAsync(student.Id)).ReturnsAsync(student);

        await _sut.UpdateGradeAsync(student.Id, 95);

        Assert.Equal(95, student.Grade);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ExistingId_DeletesAndSaves()
    {
        var student = new Student("Alice", "alice@example.com", 70);

        await _sut.DeleteAsync(student.Id);

        _studentRepoMock.Verify(r => r.DeleteAsync(student.Id), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Once);
    }

    // ── Negative Path ─────────────────────────────────────────────────────────

    [Fact]
    public async Task AddAsync_InvalidEmail_ThrowsArgumentException()
    {
        await Assert.ThrowsAsync<ArgumentException>(() =>
            _sut.AddAsync(new Student("Alice", "not-an-email", 80)));
    }

    [Fact]
    public async Task AddAsync_EmptyName_ThrowsArgumentException()
    {
        await Assert.ThrowsAsync<ArgumentException>(() =>
            _sut.AddAsync(new Student("", "alice@example.com", 80)));
    }

    [Fact]
    public async Task UpdateGradeAsync_NonExistingId_ThrowsKeyNotFoundException()
    {
        _studentRepoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((Student?)null);

        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            _sut.UpdateGradeAsync(Guid.NewGuid(), 80));
    }

    [Fact]
    public async Task AddAsync_GradeAbove100_ThrowsArgumentOutOfRangeException()
    {
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            _sut.AddAsync(new Student("Alice", "alice@example.com", 101)));
    }

    // ── Edge Cases ────────────────────────────────────────────────────────────

    [Fact]
    public async Task AddAsync_GradeAtBoundary0_Succeeds()
    {
        var student = new Student("Alice", "alice@example.com", 0);

        await _sut.AddAsync(student);

        _studentRepoMock.Verify(r => r.AddAsync(student), Times.Once);
    }

    [Fact]
    public async Task AddAsync_GradeAtBoundary100_Succeeds()
    {
        var student = new Student("Alice", "alice@example.com", 100);

        await _sut.AddAsync(student);

        _studentRepoMock.Verify(r => r.AddAsync(student), Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_NonExistingId_ReturnsNull()
    {
        _studentRepoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((Student?)null);

        var result = await _sut.GetByIdAsync(Guid.NewGuid());

        Assert.Null(result);
    }

    [Fact]
    public async Task GetAllAsync_EmptyRepository_ReturnsEmptyList()
    {
        _studentRepoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Student>());

        var result = await _sut.GetAllAsync();

        Assert.Empty(result);
    }

    [Fact]
    public async Task UpdateGradeAsync_GradeAtBoundary100_Succeeds()
    {
        var student = new Student("Alice", "alice@example.com", 50);
        _studentRepoMock.Setup(r => r.GetByIdAsync(student.Id)).ReturnsAsync(student);

        await _sut.UpdateGradeAsync(student.Id, 100);

        Assert.Equal(100, student.Grade);
    }

    [Fact]
    public async Task AddAsync_GradeNegative_ThrowsArgumentOutOfRangeException()
    {
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            _sut.AddAsync(new Student("Alice", "alice@example.com", -1)));
    }
}
