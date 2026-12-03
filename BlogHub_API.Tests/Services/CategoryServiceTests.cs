using BlogHub_API.Core.Services;
using BlogHub_API.Data.DTOs.Category;
using BlogHub_API.Data.Entities;
using BlogHub_API.Data.Interfaces;
using Moq;
using Xunit;
using BlogHub_API.Infrastructure.Exceptions;

namespace BlogHub_API.Tests.Services;

public class CategoryServiceTests
{
    private readonly Mock<ICategoryRepo> _repoMock;
    private readonly CategoryService _service;

    public CategoryServiceTests()
    {
        _repoMock = new Mock<ICategoryRepo>();
        _service = new CategoryService(_repoMock.Object);
    }

    [Fact]
    public async Task AddCategoryAsync_ValidName_AddsCategory()
    {
        // Arrange
        var dto = new CreateCategoryDto
        {
            CategoryName = "Technology"
        };

        // Act
        await _service.AddCategoryAsync(dto);

        // Assert
        _repoMock.Verify(
            repo => repo.AddCategoryAsync(
                It.Is<Category>(c =>
                    c.CategoryName == "Technology")),
            Times.Once);
    }

    [Fact]
    public async Task AddCategoryAsync_NameWithSpaces_TrimsName()
    {
        // Arrange
        var dto = new CreateCategoryDto
        {
            CategoryName = "  Technology  "
        };

        // Act
        await _service.AddCategoryAsync(dto);

        // Assert
        _repoMock.Verify(
            repo => repo.AddCategoryAsync(
                It.Is<Category>(c =>
                    c.CategoryName == "Technology")),
            Times.Once);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    public async Task AddCategoryAsync_InvalidName_ThrowsException(
        string categoryName)
    {
        // Arrange
        var dto = new CreateCategoryDto
        {
            CategoryName = categoryName
        };

        // Act and Assert
        await Assert.ThrowsAsync<BadRequestException>(
            () => _service.AddCategoryAsync(dto));

        _repoMock.Verify(
            repo => repo.AddCategoryAsync(It.IsAny<Category>()),
            Times.Never);
    }

    [Fact]
    public async Task AddCategoryAsync_NullDto_ThrowsException()
    {
        // Act and Assert
        await Assert.ThrowsAsync<ArgumentNullException>(
            () => _service.AddCategoryAsync(null!));

        _repoMock.Verify(
            repo => repo.AddCategoryAsync(It.IsAny<Category>()),
            Times.Never);
    }

    [Fact]
    public async Task GetAllAsync_ExistingCategories_ReturnsDtos()
    {
        // Arrange
        var categories = new List<Category>
        {
            new Category
            {
                CategoryID = 1,
                CategoryName = "Technology"
            },
            new Category
            {
                CategoryID = 2,
                CategoryName = "Travel"
            }
        };

        _repoMock
            .Setup(repo => repo.GetAllCategoriesAsync())
            .ReturnsAsync(categories);

        // Act
        var result = await _service.GetAllAsync();

        // Assert
        Assert.Equal(2, result.Count);

        Assert.Equal(1, result[0].CategoryID);
        Assert.Equal("Technology", result[0].CategoryName);

        Assert.Equal(2, result[1].CategoryID);
        Assert.Equal("Travel", result[1].CategoryName);
    }

    [Fact]
    public async Task GetAllAsync_NoCategories_ReturnsEmptyList()
    {
        // Arrange
        _repoMock
            .Setup(repo => repo.GetAllCategoriesAsync())
            .ReturnsAsync(new List<Category>());

        // Act
        var result = await _service.GetAllAsync();

        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetCountsAsync_ReturnsCategoryCounts()
    {
        // Arrange
        var counts = new List<CategoryCountDto>
        {
            new CategoryCountDto
            {
                CategoryID = 1,
                CategoryName = "Technology",
                PostCount = 5
            }
        };

        _repoMock
            .Setup(repo => repo.GetCategoryCountsAsync())
            .ReturnsAsync(counts);

        // Act
        var result = await _service.GetCountsAsync();

        // Assert
        var category = Assert.Single(result);

        Assert.Equal(1, category.CategoryID);
        Assert.Equal("Technology", category.CategoryName);
        Assert.Equal(5, category.PostCount);

        _repoMock.Verify(
            repo => repo.GetCategoryCountsAsync(),
            Times.Once);
    }
}