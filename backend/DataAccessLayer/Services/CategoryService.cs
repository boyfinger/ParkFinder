using Core.Constants;
using Core.Entities;
using Core.Interfaces;
using Core.Interfaces.Repositories;
using Core.Interfaces.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Linq.Expressions;
namespace DataAccessLayer.Services
{
    [Service(ServiceLifetime.Scoped)]
    public class CategoryService(IUnitOfWork uow) : ICategoryService
    {
        public async Task<IEnumerable<Category?>> GetCategories()
        {
            return await uow.GetRepository<ICategoryRepository>().GetAllAsync();
        }

        public async Task<IEnumerable<Category?>> GetRootCategories()
        {
            var queryBuilder = uow.GetRepository<ICategoryRepository>().GetQueryBuilder();
            var result = await queryBuilder
                .Where(cate => cate.ParentId == CategoryConstants.RootCategoryId).ToListAsync();
            return result;
        }

        public async Task<bool> isRootCategory(int? categoryId)
        {
            var category = await uow.GetRepository<ICategoryRepository>().GetByIdAsync(categoryId);
            return category is { ParentId: CategoryConstants.RootCategoryId };
        }

        public async Task<IEnumerable<int>> GetAllChildCategoryId(int? categoryId)
        {
            var queryBuilder = uow.GetRepository<ICategoryRepository>().GetQueryBuilder();
            var result = queryBuilder
                .Where(c => c.ParentId == categoryId);

            var childCategories = await result.Select(c => c.Id).ToListAsync();

            var allChildCategoryIds = new List<int>(childCategories);
            foreach (var childCategoryId in childCategories)
            {
                var subChildCategoryIds = await GetAllChildCategoryId(childCategoryId);
                allChildCategoryIds.AddRange(subChildCategoryIds);
            }

            if (categoryId.HasValue) allChildCategoryIds.Add(categoryId.Value);

            return allChildCategoryIds;
        }

        public async Task<IEnumerable<Category?>> GetSuggestionBySearchInput(string input)
        {
            if (string.IsNullOrEmpty(input)) return null; 
            var query = uow.GetRepository<ICategoryRepository>().GetQueryBuilder();
            var result = from category in query
                         where category.Name.ToLower().Contains(input.ToLower())
                         select category;

            var rootCategories = await FindRootCategory(await query.ToListAsync(), result);

            return rootCategories;
        }

        public async Task<IEnumerable<Category>> FindRootCategory(IEnumerable<Category> allCategories, IEnumerable<Category> matchingCategories)
        {
            if (!matchingCategories.Any())
            {
                return Enumerable.Empty<Category>();
            }
            var parentIds = matchingCategories.Select(c => c.ParentId).Distinct();
            var parents = allCategories.Where(c => parentIds.Contains(c.Id)).ToList();

            if (!parents.Any())
            {
                return matchingCategories.Where(c => c.ParentId == 0); 
            }

            return await FindRootCategory(allCategories, parents);
        }
    }
}
