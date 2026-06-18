using StudentManagement.Domain.Entities;

namespace StudentManagement.Infrastructure.Data;

public class AppDbContext
{
    public List<Student> Students { get; } = new();
}
