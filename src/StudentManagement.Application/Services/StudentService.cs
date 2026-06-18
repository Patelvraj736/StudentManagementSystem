using FluentValidation;
using StudentManagement.Application.Interfaces;
using StudentManagement.Application.Validators;
using StudentManagement.Domain.Entities;

namespace StudentManagement.Application.Services;

public class StudentService : IStudentService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly StudentValidator _validator;

    public StudentService(IUnitOfWork unitOfWork, StudentValidator validator)
    {
        _unitOfWork = unitOfWork;
        _validator = validator;
    }

    public async Task AddAsync(Student student)
    {
        var result = await _validator.ValidateAsync(student);
        if (!result.IsValid)
            throw new ValidationException(result.Errors);

        await _unitOfWork.Students.AddAsync(student);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<IEnumerable<Student>> GetAllAsync()
    {
        return await _unitOfWork.Students.GetAllAsync();
    }

    public async Task<Student?> GetByIdAsync(Guid id)
    {
        return await _unitOfWork.Students.GetByIdAsync(id);
    }

    public async Task UpdateGradeAsync(Guid id, double grade)
    {
        var student = await _unitOfWork.Students.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Student with id {id} not found.");

        student.UpdateGrade(grade);

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        await _unitOfWork.Students.DeleteAsync(id);
        await _unitOfWork.SaveChangesAsync();
    }
}
