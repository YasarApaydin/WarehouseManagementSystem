using Entity.Context;
using Entity.Entities;

namespace Repository.Repositories;
internal sealed class ProductRepository : Repository<Product>, IProductRepository
{
    public ProductRepository(AppDbContext appDbContext) : base(appDbContext)
    {
    }
}
