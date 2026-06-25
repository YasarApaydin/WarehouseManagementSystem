using Entity.Context;
using Entity.Entities;

namespace Repository.Repositories;

internal sealed class StockMovementRepository : Repository<StockMovement>, IStockMovementRepository
{
    public StockMovementRepository(AppDbContext appDbContext) : base(appDbContext)
    {
    }
}