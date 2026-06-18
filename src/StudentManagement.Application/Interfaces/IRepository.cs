namespace StudentManagement.Application.Interfaces;

public interface IRepository<T> where T : class
{
    Task AddAsync(T entity);
    Task<IEnumerable<T>> GetAllAsync();
    Task<T?> GetByIdAsync(Guid id);
    Task DeleteAsync(Guid id);
}
