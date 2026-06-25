using Entity.Common;
using System.Linq.Expressions;

namespace Repository.Repositories;
public interface IRepository<T> where T : BaseEntity
{

    IQueryable<T> GetAll();
    IQueryable<T> GetAllWithTracking();
    IQueryable<T> Where(Expression<Func<T, bool>> expression);
    IQueryable<T> WhereWithTracking(Expression<Func<T, bool>> expression);
    Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<T?> GetByIdWithTrackingAsync(Guid id, CancellationToken cancellationToken = default);
    Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> expression, CancellationToken cancellationToken = default);
    Task<T?> FirstOrDefaultWithTrackingAsync(Expression<Func<T, bool>> expression, CancellationToken cancellationToken = default);

    Task<bool> AnyAsync(Expression<Func<T, bool>> expression, CancellationToken cancellationToken = default);
    Task AddAsync(T entity, CancellationToken cancellationToken = default);
    Task AddRangeAsync(IEnumerable<T> entites, CancellationToken cancellationToken = default);
    void Update(T entity);
   
}
