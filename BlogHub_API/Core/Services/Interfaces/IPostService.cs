using BlogHub_API.Data.DTOs.Post;

namespace BlogHub_API.Core.Services.Interfaces
{
    public interface IPostService
    {
        Task<List<PostDto>> GetAllAsync();
        
        Task<PostDto> AddAsync(CreatePostDto dto, int userId);
        Task<bool> UpdateAsync(UpdatePostDto dto, int userId);
        Task<bool> DeleteAsync(int postId, int userId);
        
        Task<List<PostDto>> SearchByTitleAsync(string title);
        Task<List<PostDto>> SearchByCategoryAsync(int categoryId);
    }
}
