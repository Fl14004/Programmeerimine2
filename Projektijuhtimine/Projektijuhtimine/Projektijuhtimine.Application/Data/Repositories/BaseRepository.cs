using Microsoft.EntityFrameworkCore;
namespace Projektijuhtimine.Application.Data.Repositories;
public abstract class BaseRepository<T> : IBaseRepository<T> where T : class
{
    protected readonly ApplicationDbContext Context;
    protected BaseRepository(ApplicationDbContext context) => Context = context;
    public virtual IQueryable<T> Query => Context.Set<T>();
    public virtual Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken = default) => Context.Set<T>().FindAsync(new object[] { id }, cancellationToken).AsTask();
    public virtual async Task AddAsync(T entity, CancellationToken cancellationToken = default) => await Context.Set<T>().AddAsync(entity, cancellationToken);
    public virtual void Update(T entity) => Context.Set<T>().Update(entity);
    public virtual void Remove(T entity) => Context.Set<T>().Remove(entity);
}
