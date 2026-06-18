using StudentManagement.Domain.Entities;

namespace StudentManagement.Application.Interfaces;

public interface IStudentService
{
    Task AddAsync(Student student);
    Task<IEnumerable<Student>> GetAllAsync();
    Task<Student?> GetByIdAsync(Guid id);
    Task UpdateGradeAsync(Guid id, double grade);
    Task DeleteAsync(Guid id);
}
