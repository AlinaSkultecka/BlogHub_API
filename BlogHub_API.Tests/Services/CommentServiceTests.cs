using BlogHub_API.Core.Services;
using BlogHub_API.Data.DTOs.Comment;
using BlogHub_API.Data.Entities;
using BlogHub_API.Data.Interfaces;
using BlogHub_API.Infrastructure.Exceptions;
using Moq;
using Xunit;

namespace BlogHub_API.Tests.Services;

public class CommentServiceTests
{
    private readonly Mock<ICommentRepo> _repoMock;
    private readonly Mock<IPostRepo> _postRepoMock;
    private readonly CommentService _service;

    public CommentServiceTests()
    {
        _repoMock = new Mock<ICommentRepo>();
        _postRepoMock = new Mock<IPostRepo>();

        _service = new CommentService(
            _repoMock.Object,
            _postRepoMock.Object);
    }

    [Fact]
    public async Task GetByPostAsync_ExistingComments_ReturnsDtos()
    {
        // Arrange
        var comments = new List<Comment>
        {
            new Comment
            {
                CommentID = 1,
                Text = "Great post!",
                PostID = 10,
                UserID = 2
            }
        };

        _repoMock
            .Setup(repo => repo.GetCommentsByPostAsync(10))
            .ReturnsAsync(comments);

        // Act
        var result = await _service.GetByPostAsync(10);

        // Assert
        var comment = Assert.Single(result);

        Assert.Equal(1, comment.CommentID);
        Assert.Equal("Great post!", comment.Text);
        Assert.Equal(10, comment.PostID);
        Assert.Equal(2, comment.UserID);
    }

    [Fact]
    public async Task GetByPostAsync_NoComments_ReturnsEmptyList()
    {
        // Arrange
        _repoMock
            .Setup(repo => repo.GetCommentsByPostAsync(10))
            .ReturnsAsync(new List<Comment>());

        // Act
        var result = await _service.GetByPostAsync(10);

        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task AddAsync_AnotherUsersPost_AddsComment()
    {
        // Arrange
        var post = new Post
        {
            PostID = 10,
            UserID = 1
        };

        var dto = new CreateCommentDto
        {
            PostID = 10,
            Text = "Great post!"
        };

        _postRepoMock
            .Setup(repo => repo.GetByIdAsync(10))
            .ReturnsAsync(post);

        // Act
        await _service.AddAsync(dto, 2);

        // Assert
        _repoMock.Verify(
            repo => repo.AddCommentAsync(
                It.Is<Comment>(c =>
                    c.Text == "Great post!" &&
                    c.PostID == 10 &&
                    c.UserID == 2)),
            Times.Once);
    }

    [Fact]
    public async Task AddAsync_PostDoesNotExist_ThrowsException()
    {
        // Arrange
        var dto = new CreateCommentDto
        {
            PostID = 999,
            Text = "Great post!"
        };

        _postRepoMock
            .Setup(repo => repo.GetByIdAsync(999))
            .ReturnsAsync((Post?)null);

        // Act and Assert
        await Assert.ThrowsAsync<BadRequestException>(
            () => _service.AddAsync(dto, 2));

        _repoMock.Verify(
            repo => repo.AddCommentAsync(It.IsAny<Comment>()),
            Times.Never);
    }

    [Fact]
    public async Task AddAsync_OwnPost_ThrowsException()
    {
        // Arrange
        var post = new Post
        {
            PostID = 10,
            UserID = 2
        };

        var dto = new CreateCommentDto
        {
            PostID = 10,
            Text = "My own post"
        };

        _postRepoMock
            .Setup(repo => repo.GetByIdAsync(10))
            .ReturnsAsync(post);

        // Act and Assert
        await Assert.ThrowsAsync<ForbiddenException>(
            () => _service.AddAsync(dto, 2));

        _repoMock.Verify(
            repo => repo.AddCommentAsync(It.IsAny<Comment>()),
            Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_SuccessfulDeletion_ReturnsTrue()
    {
        // Arrange
        _repoMock
            .Setup(repo => repo.DeleteCommentAsync(1, 2))
            .ReturnsAsync(true);

        // Act
        var result = await _service.DeleteAsync(1, 2);

        // Assert
        Assert.True(result);

        _repoMock.Verify(
            repo => repo.DeleteCommentAsync(1, 2),
            Times.Once);
    }
}