using BlogHub_API.Data.DTOs.Comment;

namespace BlogHub_API.Core.Services.Interfaces
{
    public interface ICommentService
    {
        Task<List<CommentResponseDto>> GetByPostAsync(int postId);
        
        Task AddAsync(CreateCommentDto dto, int userId);
        Task<bool> DeleteAsync(int commentId, int userId);
    }
}

