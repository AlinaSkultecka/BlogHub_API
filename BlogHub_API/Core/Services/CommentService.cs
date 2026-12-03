using BlogHub_API.Core.Services.Interfaces;
using BlogHub_API.Data.DTOs.Comment;
using BlogHub_API.Data.Entities;
using BlogHub_API.Data.Interfaces;
using BlogHub_API.Infrastructure.Exceptions;

namespace BlogHub_API.Core.Services;

public class CommentService : ICommentService
{
    private readonly ICommentRepo _repo;
    private readonly IPostRepo _postRepo;

    public CommentService(ICommentRepo repo, IPostRepo postRepo)
    {
        _repo = repo;
        _postRepo = postRepo;
    }

    public async Task<List<CommentResponseDto>> GetByPostAsync(int postId)
    {
        var comments = await _repo.GetCommentsByPostAsync(postId);

        return comments.Select(c => new CommentResponseDto
        {
            CommentID = c.CommentID,
            Text = c.Text,
            PostID = c.PostID,
            UserID = c.UserID
        }).ToList();
    }

    public async Task AddAsync(CreateCommentDto dto, int userId)
    {
        var targetPost = await _postRepo.GetByIdAsync(dto.PostID);

        if (targetPost == null)
        {
            throw new BadRequestException("Post not found.");
        }

        if (targetPost.UserID == userId)
        {
            throw new ForbiddenException(
                "You cannot comment on your own post.");
        }

        var comment = new Comment
        {
            Text = dto.Text,
            PostID = dto.PostID,
            UserID = userId
        };

        await _repo.AddCommentAsync(comment);
    }

    public Task<bool> DeleteAsync(int commentId, int userId)
    {
        return _repo.DeleteCommentAsync(commentId, userId);
    }
}