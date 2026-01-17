using Core.Entities;

namespace Core.Interfaces.Services
{
    public interface ICategoryService
    {
        Task<IEnumerable<Category?>> GetCategories();
        Task<bool> isRootCategory(int? categoryId);
        Task<IEnumerable<int>> GetAllChildCategoryId(int? categoryId);
        Task<IEnumerable<Category?>> GetRootCategories();
        Task<IEnumerable<Category?>> GetSuggestionBySearchInput(String input);
    }
}
