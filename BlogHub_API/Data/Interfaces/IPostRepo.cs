using BlogHub_API.Data.Entities;

namespace BlogHub_API.Data.Interfaces
{
    public interface IPostRepo
    {
        Task<List<Post>> GetAllPostsAsync();
        Task<Post?> GetByIdAsync(int postId);

        Task AddPostAsync(Post post);
        Task<bool> UpdatePostAsync(Post post);
        Task<bool> DeletePostAsync(int postId, int userId);

        Task<List<Post>> SearchByTitleAsync(string title);
        Task<List<Post>> SearchByCategoryAsync(int categoryId);
    }
}

