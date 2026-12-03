using BlogHub_API.Data.DTOs.Category;
using BlogHub_API.Data.Entities;
using BlogHub_API.Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BlogHub_API.Data.Repositories;

public class CategoryRepo : ICategoryRepo
{
    private readonly AppDbContext _context;

    public CategoryRepo(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Category>> GetAllCategoriesAsync()
    {
        return await _context.Categories
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<List<CategoryCountDto>> GetCategoryCountsAsync()
    {
        return await _context.Categories
            .Select(c => new CategoryCountDto
            {
                CategoryID = c.CategoryID,
                CategoryName = c.CategoryName,
                PostCount = c.Posts.Count()
            })
            .ToListAsync();
    }

    public async Task AddCategoryAsync(Category category)
    {
        await _context.Categories.AddAsync(category);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> CategoryExistsAsync(int categoryId)
    {
        return await _context.Categories
            .AnyAsync(c => c.CategoryID == categoryId);
    }
}
