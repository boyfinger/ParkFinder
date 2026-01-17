using Core.Entities;
using Core.Extensions;
using Core.Helpers;
using Core.Interfaces;
using Core.Interfaces.Repositories;
using Core.Interfaces.Services;
using Core.Models.Request.ProductRequest;
using Core.Models.Response.ProductResponse;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Linq.Expressions;

namespace DataAccessLayer.Services
{
    [Service(ServiceLifetime.Scoped)]
    public class ProductService(IUnitOfWork uow, ICategoryService categoryService, PricingHelpers helpers) : IProductService
    {
        public async Task<GetProductResponse> GetProduct(GetProductRequest req)
        {
            var query = uow.GetRepository<IProductRepository>().GetQueryBuilder()
                .Include(product => product.Cate)
                .Include(product => product.ProductPricings);

            var categoryIdList = await categoryService.GetAllChildCategoryId(req.CategoryId);

            var products = from product in query
                           where (req.Search == null || product.Name.ToLower().Contains(req.Search.ToLower()))
                           && (req.Status == null || product.Status == req.Status)
                           && (req.CategoryId == null || categoryIdList.Contains(product.CateId)) select product;
            var paginatedList = PaginationHelpers.PaginateResult(products,req.PageIndex,req.PageSize);

            return new GetProductResponse(paginatedList, paginatedList.TotalCount); 
        }

        public async Task<Product?> GetProductById(int productId)
        {
            var query = uow.GetRepository<IProductRepository>().GetQueryBuilder()
                .Include(product => product.Cate)
                .Include(product => product.ProductPricings);

            var product = await query
                .FirstOrDefaultAsync(p => p.Id == productId);

            return product;
        }


        public async Task AddProductAsync(AddProductRequest req)
        {
            var product = new Product(req.Id, req.Name, req.Status, req.Description, req.Quantity, req.NumOfOrders, req.Rating, req.CateId, req.SizeId, req.Image); 
            uow.GetRepository<IProductRepository>().AddAsync(product);
            await uow.SaveAsync();
        }

        public async Task UpdateProductAsync(AddProductRequest req)
        {
            var product = new Product(req.Id, req.Name, req.Status, req.Description, req.Quantity, req.NumOfOrders, req.Rating, req.CateId, req.SizeId, req.Image);
            uow.GetRepository<IProductRepository>().UpdateAsync(product);
            await uow.SaveAsync();
        }

        public async Task<Expression<Func<Product?, bool>>> CreateExpression(int? categoryId, string? search, int? status)
        {
            Expression<Func<Product?, bool>>? expression = null;
            if (categoryId != null) expression = await QueryProductByCategory(categoryId);
            if (search != null) expression = expression!.AndAlso(p => p!.Name.ToLower().Contains(search.ToLower()));
            if (status != null) expression = expression!.AndAlso(p => p!.Status == status);
            return expression!;

        }

        public async Task<Expression<Func<Product?, bool>>> QueryProductByCategory(int? categoryId)
        {
            if (!await categoryService.isRootCategory(categoryId)) return p => p!.CateId == categoryId;  
            var allCategoryIds = await categoryService.GetAllChildCategoryId(categoryId);
            return p => allCategoryIds.Contains(p!.CateId);
        }

        public async Task<Product?> GetNewestAddedProduct()
        {
            return await uow.GetRepository<IProductRepository>().FirstOrDefaultAsync(
                    orderBy: q => q.OrderByDescending(p => p.Id)
                );
        }

        public async Task<IEnumerable<Product>> GetSuggestionBySearchInput(string input, int numberOfSuggestions)
        {
            var query = uow.GetRepository<IProductRepository>().GetQueryBuilder();
            var result = from product in query
                         where product.Name.ToLower().Contains(input.ToLower())
                         select product;
            return await result.Take(numberOfSuggestions).ToListAsync();
        }
    }
}