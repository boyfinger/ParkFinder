
using System.Linq.Expressions;
namespace Core.Interfaces.Repositories
{
    public interface IGeneralRepository<T> where T : class
    {
        IQueryable<T> GetQueryBuilder();
        Task<IEnumerable<T>> GetAllAsync();
        Task<T?> GetByIdAsync(int? id);
        void AddAsync(T entity);
        void UpdateAsync(T entity);
        void DeleteAsync(T entity);
        Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>>? filter = null,
                                    Func<IQueryable<T>,
                                    IOrderedQueryable<T>>? orderBy = null);
    }
}
