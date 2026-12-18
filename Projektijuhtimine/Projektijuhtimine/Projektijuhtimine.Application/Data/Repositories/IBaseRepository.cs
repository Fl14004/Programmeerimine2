using Microsoft.EntityFrameworkCore;
namespace Projektijuhtimine.Application.Data.Repositories;
public interface IBaseRepository<T> where T : class
{
    IQueryable<T> Query { get; }
    Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task AddAsync(T entity, CancellationToken cancellationToken = default);
    void Update(T entity);
    void Remove(T entity);
}
