using BlogHub_API.Core.Services;
using BlogHub_API.Data.DTOs.Post;
using BlogHub_API.Data.Entities;
using BlogHub_API.Data.Interfaces;
using Moq;
using Xunit;
using BlogHub_API.Infrastructure.Exceptions;

namespace BlogHub_API.Tests.Services;

public class PostServiceTests
{
    private readonly Mock<IPostRepo> _repoMock;
    private readonly Mock<ICategoryRepo> _categoryRepoMock;
    private readonly PostService _service;

    public PostServiceTests()
    {
        _repoMock = new Mock<IPostRepo>();
        _categoryRepoMock = new Mock<ICategoryRepo>();

        _service = new PostService(
            _repoMock.Object,
            _categoryRepoMock.Object);
    }

    [Fact]
    public async Task GetAllAsync_ExistingPosts_ReturnsDtos()
    {
        // Arrange
        var posts = new List<Post>
        {
            new Post
            {
                PostID = 1,
                Title = "Learning C#",
                Text = "Introduction to C#",
                UserID = 2,
                CategoryID = 4
            }
        };

        _repoMock
            .Setup(repo => repo.GetAllPostsAsync())
            .ReturnsAsync(posts);

        // Act
        var result = await _service.GetAllAsync();

        // Assert
        var post = Assert.Single(result);

        Assert.Equal(1, post.PostID);
        Assert.Equal("Learning C#", post.Title);
        Assert.Equal("Introduction to C#", post.Text);
        Assert.Equal(2, post.UserID);
        Assert.Equal(4, post.CategoryID);
    }

    [Fact]
    public async Task GetAllAsync_NoPosts_ReturnsEmptyList()
    {
        // Arrange
        _repoMock
            .Setup(repo => repo.GetAllPostsAsync())
            .ReturnsAsync(new List<Post>());

        // Act
        var result = await _service.GetAllAsync();

        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task AddAsync_ValidCategory_CreatesPost()
    {
        // Arrange
        var dto = new CreatePostDto
        {
            Title = "Learning C#",
            Text = "Introduction to C#",
            CategoryID = 4
        };

        _categoryRepoMock
            .Setup(repo => repo.CategoryExistsAsync(4))
            .ReturnsAsync(true);

        // Simulate the database generating a post ID.
        _repoMock
            .Setup(repo => repo.AddPostAsync(It.IsAny<Post>()))
            .Callback<Post>(post => post.PostID = 10)
            .Returns(Task.CompletedTask);

        // Act
        var result = await _service.AddAsync(dto, 2);

        // Assert
        Assert.Equal(10, result.PostID);
        Assert.Equal("Learning C#", result.Title);
        Assert.Equal("Introduction to C#", result.Text);
        Assert.Equal(2, result.UserID);
        Assert.Equal(4, result.CategoryID);

        _repoMock.Verify(
            repo => repo.AddPostAsync(
                It.Is<Post>(p =>
                    p.UserID == 2 &&
                    p.CategoryID == 4 &&
                    p.Title == "Learning C#" &&
                    p.Text == "Introduction to C#")),
            Times.Once);
    }

    [Fact]
    public async Task AddAsync_InvalidCategory_ThrowsException()
    {
        // Arrange
        var dto = new CreatePostDto
        {
            Title = "Learning C#",
            Text = "Introduction to C#",
            CategoryID = 999
        };

        _categoryRepoMock
            .Setup(repo => repo.CategoryExistsAsync(999))
            .ReturnsAsync(false);

        // Act and Assert
        await Assert.ThrowsAsync<BadRequestException>(
            () => _service.AddAsync(dto, 2));

        _repoMock.Verify(
            repo => repo.AddPostAsync(It.IsAny<Post>()),
            Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_ValidPost_ReturnsTrue()
    {
        // Arrange
        var dto = new UpdatePostDto
        {
            PostID = 10,
            Title = "Updated title",
            Text = "Updated text",
            CategoryID = 4
        };

        _categoryRepoMock
            .Setup(repo => repo.CategoryExistsAsync(4))
            .ReturnsAsync(true);

        _repoMock
            .Setup(repo => repo.UpdatePostAsync(It.IsAny<Post>()))
            .ReturnsAsync(true);

        // Act
        var result = await _service.UpdateAsync(dto, 2);

        // Assert
        Assert.True(result);

        _repoMock.Verify(
            repo => repo.UpdatePostAsync(
                It.Is<Post>(p =>
                    p.PostID == 10 &&
                    p.UserID == 2 &&
                    p.Title == "Updated title" &&
                    p.Text == "Updated text" &&
                    p.CategoryID == 4)),
            Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_InvalidCategory_ThrowsException()
    {
        // Arrange
        var dto = new UpdatePostDto
        {
            PostID = 10,
            Title = "Updated title",
            Text = "Updated text",
            CategoryID = 999
        };

        _categoryRepoMock
            .Setup(repo => repo.CategoryExistsAsync(999))
            .ReturnsAsync(false);

        // Act and Assert
        await Assert.ThrowsAsync<BadRequestException>(
            () => _service.UpdateAsync(dto, 2));

        _repoMock.Verify(
            repo => repo.UpdatePostAsync(It.IsAny<Post>()),
            Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_SuccessfulDeletion_ReturnsTrue()
    {
        // Arrange
        _repoMock
            .Setup(repo => repo.DeletePostAsync(10, 2))
            .ReturnsAsync(true);

        // Act
        var result = await _service.DeleteAsync(10, 2);

        // Assert
        Assert.True(result);

        _repoMock.Verify(
            repo => repo.DeletePostAsync(10, 2),
            Times.Once);
    }

    [Fact]
    public async Task SearchByTitleAsync_MatchingPosts_ReturnsDtos()
    {
        // Arrange
        var posts = new List<Post>
        {
            new Post
            {
                PostID = 1,
                Title = "Learning C#",
                Text = "Introduction to C#",
                UserID = 2,
                CategoryID = 4
            }
        };

        _repoMock
            .Setup(repo => repo.SearchByTitleAsync("C#"))
            .ReturnsAsync(posts);

        // Act
        var result = await _service.SearchByTitleAsync("C#");

        // Assert
        var post = Assert.Single(result);

        Assert.Equal(1, post.PostID);
        Assert.Equal("Learning C#", post.Title);

        _repoMock.Verify(
            repo => repo.SearchByTitleAsync("C#"),
            Times.Once);
    }

    [Fact]
    public async Task SearchByCategoryAsync_MatchingPosts_ReturnsDtos()
    {
        // Arrange
        var posts = new List<Post>
        {
            new Post
            {
                PostID = 1,
                Title = "Learning C#",
                Text = "Introduction to C#",
                UserID = 2,
                CategoryID = 4
            }
        };

        _repoMock
            .Setup(repo => repo.SearchByCategoryAsync(4))
            .ReturnsAsync(posts);

        // Act
        var result = await _service.SearchByCategoryAsync(4);

        // Assert
        var post = Assert.Single(result);

        Assert.Equal(1, post.PostID);
        Assert.Equal(4, post.CategoryID);

        _repoMock.Verify(
            repo => repo.SearchByCategoryAsync(4),
            Times.Once);
    }
}