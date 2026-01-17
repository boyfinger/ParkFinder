
using Core.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;


namespace DataAccessLayer.Repositories
{
    public class GeneralRepository<T>(ParkFinderMasterContext context) : IGeneralRepository<T>
        where T : class
    {
    
        protected readonly DbSet<T> DbSet = context.Set<T>();
        public void AddAsync(T entity)
        {
           context.Set<T>().AddAsync(entity);
        }

        public void DeleteAsync(T entity)
        {
            context.Set<T>().Remove(entity);
        }

        public virtual async Task<T?> FirstOrDefaultAsync(
            Expression<Func<T, bool>>? filter = null,
            Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null)
        {
            IQueryable<T> query = DbSet;

            if (filter != null)
            {
                query = query.Where(filter);
            }

            if (orderBy != null)
            {
                query = orderBy(query);
            }

            return await query.FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await context.Set<T>().ToListAsync();
        }

        public async Task<T?> GetByIdAsync(int? id)
        {
            return await context.Set<T>().FindAsync(id); 
        }

        public IQueryable<T> GetQueryBuilder()
        {
            return context.Set<T>(); 
        }

        public void UpdateAsync(T entity)
        {
            context.Set<T>().Update(entity);
        }
    }
}
