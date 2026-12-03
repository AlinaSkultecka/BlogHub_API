using BlogHub_API.Data.DTOs.Category;

namespace BlogHub_API.Core.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<List<CategoryResponseDto>> GetAllAsync();
        Task<List<CategoryCountDto>> GetCountsAsync();

        Task AddCategoryAsync(CreateCategoryDto dto);
    }
}

