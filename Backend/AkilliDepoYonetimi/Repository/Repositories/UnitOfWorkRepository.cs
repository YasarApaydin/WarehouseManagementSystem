
using Entity.Context;

namespace Repository.Repositories;
internal sealed class UnitOfWorkRepository : IUnitOfWorkRepository
{

    private readonly AppDbContext _context;

    public UnitOfWorkRepository(AppDbContext context)
    {
        _context = context;
    }
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }
}
