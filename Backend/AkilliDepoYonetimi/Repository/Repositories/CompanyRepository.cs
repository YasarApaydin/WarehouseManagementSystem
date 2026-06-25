using Entity.Context;
using Entity.Entities;

namespace Repository.Repositories;
internal sealed class CompanyRepository : Repository<Company>, ICompanyRepository
{
    public CompanyRepository(AppDbContext appDbContext) : base(appDbContext)
    {
    }
}
