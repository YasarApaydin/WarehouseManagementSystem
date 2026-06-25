namespace Repository.Repositories;
public interface IUnitOfWorkRepository
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
