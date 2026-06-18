using StudentManagement.Application.Interfaces;
using StudentManagement.Infrastructure.Data;

namespace StudentManagement.Infrastructure.Repositories;

public class GenericRepository<T> : IRepository<T> where T : class
{
    private readonly List<T> _set;

    public GenericRepository(AppDbContext context)
    {
        _set = (List<T>)typeof(AppDbContext)
            .GetProperties()
            .First(p => p.PropertyType == typeof(List<T>))
            .GetValue(context)!;
    }

    public Task AddAsync(T entity)
    {
        _set.Add(entity);
        return Task.CompletedTask;
    }

    public Task<IEnumerable<T>> GetAllAsync()
    {
        return Task.FromResult<IEnumerable<T>>(_set.ToList());
    }

    public Task<T?> GetByIdAsync(Guid id)
    {
        var entity = _set.FirstOrDefault(e =>
        {
            var prop = typeof(T).GetProperty("Id");
            return prop is not null && prop.GetValue(e) is Guid guid && guid == id;
        });

        return Task.FromResult(entity);
    }

    public Task DeleteAsync(Guid id)
    {
        var entity = _set.FirstOrDefault(e =>
        {
            var prop = typeof(T).GetProperty("Id");
            return prop is not null && prop.GetValue(e) is Guid guid && guid == id;
        });

        if (entity is not null)
            _set.Remove(entity);

        return Task.CompletedTask;
    }
}
