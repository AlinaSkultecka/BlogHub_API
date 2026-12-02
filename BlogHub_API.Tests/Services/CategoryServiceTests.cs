using BlogHub_API.Core.Services;
using BlogHub_API.Data.DTOs.Category;
using BlogHub_API.Data.Entities;
using BlogHub_API.Data.Interfaces;
using Moq;
using Xunit;

namespace BlogHub_API.Tests.Services;

public class CategoryServiceTests
{
    [Fact]
    public async Task AddCategoryAsync_ValidName_AddsCategory()
    {
        // Arrange
        var repoMock = new Mock<ICategoryRepo>();
        var service = new CategoryService(repoMock.Object);

        var dto = new CreateCategoryDto
        {
            CategoryName = "Technology"
        };

        // Act
        await service.AddCategoryAsync(dto);

        // Assert
        repoMock.Verify(
            repo => repo.AddCategoryAsync(
                It.Is<Category>(c =>
                    c.CategoryName == "Technology")),
            Times.Once);
    }
}