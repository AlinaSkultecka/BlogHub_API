using BlogHub_API.Core.Services.Interfaces;
using BlogHub_API.Data.DTOs.Post;
using BlogHub_API.Data.Entities;
using BlogHub_API.Data.Interfaces;
using BlogHub_API.Infrastructure.Exceptions;

namespace BlogHub_API.Core.Services;

public class PostService : IPostService
{
    private readonly IPostRepo _repo;
    private readonly ICategoryRepo _categoryRepo;

    public PostService(
        IPostRepo repo,
        ICategoryRepo categoryRepo)
    {
        _repo = repo;
        _categoryRepo = categoryRepo;
    }

    public async Task<List<PostDto>> GetAllAsync()
    {
        var posts = await _repo.GetAllPostsAsync();

        return posts.Select(MapToDto).ToList();
    }

    public async Task<PostDto> AddAsync(
        CreatePostDto dto, int userId)
    {
        await ValidateCategoryAsync(dto.CategoryID);

        var post = new Post
        {
            Title = dto.Title,
            Text = dto.Text,
            CategoryID = dto.CategoryID,
            UserID = userId
        };

        await _repo.AddPostAsync(post);

        return MapToDto(post);
    }

    public async Task<bool> UpdateAsync(
        UpdatePostDto dto, int userId)
    {
        await ValidateCategoryAsync(dto.CategoryID);

        var post = new Post
        {
            PostID = dto.PostID,
            Title = dto.Title,
            Text = dto.Text,
            CategoryID = dto.CategoryID,
            UserID = userId
        };

        return await _repo.UpdatePostAsync(post);
    }

    public Task<bool> DeleteAsync(int postId, int userId)
    {
        return _repo.DeletePostAsync(postId, userId);
    }

    public async Task<List<PostDto>> SearchByTitleAsync(string title)
    {
        var posts = await _repo.SearchByTitleAsync(title);

        return posts.Select(MapToDto).ToList();
    }

    public async Task<List<PostDto>> SearchByCategoryAsync(
        int categoryId)
    {
        var posts = await _repo.SearchByCategoryAsync(categoryId);

        return posts.Select(MapToDto).ToList();
    }

    private async Task ValidateCategoryAsync(int categoryId)
    {
        if (!await _categoryRepo.CategoryExistsAsync(categoryId))
        {
            throw new BadRequestException("Category does not exist.");
        }
    }

    private static PostDto MapToDto(Post post)
    {
        return new PostDto
        {
            PostID = post.PostID,
            Title = post.Title,
            Text = post.Text,
            CategoryID = post.CategoryID,
            UserID = post.UserID
        };
    }
}