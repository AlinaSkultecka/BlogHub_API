using BlogHub_API.Data.Entities;

namespace BlogHub_API.Data.Interfaces
{
    public interface ICommentRepo
    {
        Task<List<Comment>> GetCommentsByPostAsync(int postId);
        Task AddCommentAsync(Comment comment);
        Task<bool> DeleteCommentAsync(int commentId, int userId);
    }
}

