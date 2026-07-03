namespace ProductManagement.Infrastructure.Interfaces;

public interface IUnitOfWork : IAsyncDisposable, IDisposable
{
    IRepository<T> Repository<T>() where T : class;

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    Task<ITransaction> BeginTransactionAsync(CancellationToken cancellationToken = default);
}
