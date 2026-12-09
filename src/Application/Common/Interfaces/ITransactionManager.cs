namespace Application.Common.Interfaces;

public interface ITransactionManager
{
    Task<IDatabaseTransaction> BeginTransactionAsync(CancellationToken cancellationToken);
}

public interface IDatabaseTransaction : IAsyncDisposable
{
    Task CommitAsync(CancellationToken cancellationToken);

    Task RollbackAsync(CancellationToken cancellationToken);
}