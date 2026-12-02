using AutoMapper;
using BlogHub_API.Core.Services.Interfaces;
using BlogHub_API.Data.DTOs.Post;
using BlogHub_API.Data.Entities;
using BlogHub_API.Data.Interfaces;

namespace BlogHub_API.Core.Services;

public class PostService : IPostService
{
    private readonly IPostRepo _repo;
    private readonly IMapper _mapper;
    private readonly ICategoryRepo _categoryRepo;

    public PostService(
        IPostRepo repo,
        IMapper mapper,
        ICategoryRepo categoryRepo)
    {
        _repo = repo;
        _mapper = mapper;
        _categoryRepo = categoryRepo;
    }

    public async Task<List<PostDto>> GetAllAsync()
    {
        var posts = await _repo.GetAllPostsAsync();

        return _mapper.Map<List<PostDto>>(posts);
    }

    public async Task<PostDto> AddAsync(CreatePostDto dto, int userId)
    {
        await ValidateCategoryAsync(dto.CategoryID);

        var post = _mapper.Map<Post>(dto);
        post.UserID = userId;

        await _repo.AddPostAsync(post);

        return _mapper.Map<PostDto>(post);
    }

    public async Task<bool> UpdateAsync(UpdatePostDto dto, int userId)
    {
        await ValidateCategoryAsync(dto.CategoryID);

        var post = _mapper.Map<Post>(dto);
        post.UserID = userId;

        return await _repo.UpdatePostAsync(post);
    }

    public Task<bool> DeleteAsync(int postId, int userId)
    {
        return _repo.DeletePostAsync(postId, userId);
    }

    public async Task<List<PostDto>> SearchByTitleAsync(string title)
    {
        var posts = await _repo.SearchByTitleAsync(title);

        return _mapper.Map<List<PostDto>>(posts);
    }

    public async Task<List<PostDto>> SearchByCategoryAsync(int categoryId)
    {
        var posts = await _repo.SearchByCategoryAsync(categoryId);

        return _mapper.Map<List<PostDto>>(posts);
    }

    private async Task ValidateCategoryAsync(int categoryId)
    {
        if (!await _categoryRepo.CategoryExistsAsync(categoryId))
        {
            throw new ArgumentException("Category does not exist.");
        }
    }
}