
using Core.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.Concurrent;
namespace DataAccessLayer.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ParkFinderMasterContext _context;
        private readonly IServiceProvider _serviceProvider;
        private readonly ConcurrentDictionary<Type, object> _repositories = new();

        public UnitOfWork(ParkFinderMasterContext context, IServiceProvider serviceProvider)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
        }

        public TRepository GetRepository<TRepository>() where TRepository : class
        {
            var type = typeof(TRepository);

            if (!_repositories.TryGetValue(type, out var repository))
            {
                repository = _serviceProvider.GetRequiredService<TRepository>();
                _repositories[type] = repository;
            }

            return (TRepository)repository;
        }

        public async Task<int> SaveAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
