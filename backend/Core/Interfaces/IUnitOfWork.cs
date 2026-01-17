

namespace Core.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        TRepository GetRepository<TRepository>() where TRepository : class;
        Task<int> SaveAsync();
    }
}
