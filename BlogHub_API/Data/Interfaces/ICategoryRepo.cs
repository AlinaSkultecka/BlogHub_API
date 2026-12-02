using BlogHub_API.Data.DTOs.Category;
using BlogHub_API.Data.Entities;

namespace BlogHub_API.Data.Interfaces
{
    public interface ICategoryRepo
    {
        Task<List<Category>> GetAllCategoriesAsync();
        Task<List<CategoryCountDto>> GetCategoryCountsAsync();
        Task AddCategoryAsync(Category category);
        Task<bool> CategoryExistsAsync(int categoryId);
    }
}