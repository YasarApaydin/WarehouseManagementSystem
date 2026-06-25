using Entity.Context;
using Entity.Entities;

namespace Repository.Repositories;
internal sealed class CategoryRepository : Repository<Category>, ICategoryRepository
{
    public CategoryRepository(AppDbContext appDbContext) : base(appDbContext)
    {
    }
}
