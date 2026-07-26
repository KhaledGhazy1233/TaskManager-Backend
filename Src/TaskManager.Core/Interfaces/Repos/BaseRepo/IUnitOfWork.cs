namespace TaskManager.Core.Interfaces.Repos.BaseRepo
{
    public interface IUnitOfWork : IAsyncDisposable, IDisposable
    {
        /// <summary>
        /// Persists all pending changes to the database and returns the number of state entries written.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token for the operation.</param>
        /// <returns>The number of state entries written to the database.</returns>
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Begins a new database transaction.
        /// </summary>
        Task BeginTransactionAsync();

        /// <summary>
        /// Commits the current transaction, making all changes permanent.
        /// </summary>
        Task CommitAsync();

        /// <summary>
        /// Rolls back the current transaction, discarding all pending changes.
        /// </summary>
        Task RollbackAsync();
    }
}
