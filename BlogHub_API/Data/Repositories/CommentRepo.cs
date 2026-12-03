using BlogHub_API.Data.Entities;
using BlogHub_API.Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BlogHub_API.Data.Repositories;

public class CommentRepo : ICommentRepo
{
    private readonly AppDbContext _context;

    public CommentRepo(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Comment>> GetCommentsByPostAsync(int postId)
    {
        return await _context.Comments
            .AsNoTracking()
            .Where(c => c.PostID == postId)
            .ToListAsync();
    }

    public async Task AddCommentAsync(Comment comment)
    {
        await _context.Comments.AddAsync(comment);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> DeleteCommentAsync(int commentId, int userId)
    {
        var comment = await _context.Comments
            .SingleOrDefaultAsync(c =>
                c.CommentID == commentId &&
                c.UserID == userId);

        if (comment == null)
        {
            return false;
        }

        _context.Comments.Remove(comment);
        await _context.SaveChangesAsync();

        return true;
    }
}
