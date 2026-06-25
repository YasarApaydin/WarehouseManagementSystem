using Entity.Common;
using Entity.Context;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Repository.Repositories;
internal class Repository<T> : IRepository<T> where T : BaseEntity
{
    private readonly AppDbContext context;
    private readonly DbSet<T> values;

    public Repository(AppDbContext appDbContext)
    {
        context = appDbContext;
        values = context.Set<T>();

    }
    public async Task AddAsync(T entity, CancellationToken cancellationToken = default)
    {
        await values.AddAsync(entity, cancellationToken);
    }

    public async Task AddRangeAsync(IEnumerable<T> entites, CancellationToken cancellationToken = default)
    {
        await values.AddRangeAsync(entites, cancellationToken);
    }

    public async Task<bool> AnyAsync(Expression<Func<T, bool>> expression, CancellationToken cancellationToken = default)
    {
        return await values.AsNoTracking().Where(x => !x.IsDeleted).AnyAsync(expression, cancellationToken);
    }




    public async Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> expression, CancellationToken cancellationToken = default)
    {
        return await values.AsNoTracking().Where(x => !x.IsDeleted).FirstOrDefaultAsync(expression, cancellationToken);
    }

    public async Task<T?> FirstOrDefaultWithTrackingAsync(Expression<Func<T, bool>> expression, CancellationToken cancellationToken = default)
    {
        return await values.Where(x => !x.IsDeleted).FirstOrDefaultAsync(expression, cancellationToken);
    }

    public IQueryable<T> GetAll()
    {
        return values.AsNoTracking().Where(x => !x.IsDeleted);
    }

    public IQueryable<T> GetAllWithTracking()
    {
        return values.Where(x => !x.IsDeleted);
    }

    public async Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await values.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, cancellationToken);
    }

    public async Task<T?> GetByIdWithTrackingAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await values.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, cancellationToken);
    }

    public void Update(T entity)
    {
        values.Update(entity);
    }

    public IQueryable<T> Where(Expression<Func<T, bool>> expression)
    {
        return values.AsNoTracking().Where(x => !x.IsDeleted).Where(expression);
    }

    public IQueryable<T> WhereWithTracking(Expression<Func<T, bool>> expression)
    {
        return values.Where(x => !x.IsDeleted).Where(expression);
    }
}
