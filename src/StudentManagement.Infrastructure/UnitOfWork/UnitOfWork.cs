using StudentManagement.Application.Interfaces;
using StudentManagement.Infrastructure.Data;
using StudentManagement.Infrastructure.Repositories;

namespace StudentManagement.Infrastructure.UnitOfWork;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public IStudentRepository Students { get; }

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
        Students = new StudentRepository(_context);
    }

    public Task SaveChangesAsync()
    {
        return Task.CompletedTask;
    }

    public void Dispose()
    {
        GC.SuppressFinalize(this);
    }
}
