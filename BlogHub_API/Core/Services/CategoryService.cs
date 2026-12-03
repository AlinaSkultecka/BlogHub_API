using BlogHub_API.Core.Services.Interfaces;
using BlogHub_API.Data.DTOs.Category;
using BlogHub_API.Data.Entities;
using BlogHub_API.Data.Interfaces;
using BlogHub_API.Infrastructure.Exceptions;

namespace BlogHub_API.Core.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepo _repo;

    public CategoryService(ICategoryRepo repo)
    {
        _repo = repo;
    }

    public async Task<List<CategoryResponseDto>> GetAllAsync()
    {
        var categories = await _repo.GetAllCategoriesAsync();

        return categories.Select(c => new CategoryResponseDto
        {
            CategoryID = c.CategoryID,
            CategoryName = c.CategoryName
        }).ToList();
    }

    public Task<List<CategoryCountDto>> GetCountsAsync()
    {
        return _repo.GetCategoryCountsAsync();
    }

    public async Task AddCategoryAsync(CreateCategoryDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        if (string.IsNullOrWhiteSpace(dto.CategoryName))
        {
            throw new BadRequestException("Category name is required.");
        }

        var category = new Category
        {
            CategoryName = dto.CategoryName.Trim()
        };

        await _repo.AddCategoryAsync(category);
    }
}

