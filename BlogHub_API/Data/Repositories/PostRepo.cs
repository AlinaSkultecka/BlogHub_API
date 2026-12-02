using BlogHub_API.Data.Entities;
using BlogHub_API.Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BlogHub_API.Data.Repositories;

public class PostRepo : IPostRepo
{
    private readonly AppDbContext _context;

    public PostRepo(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Post>> GetAllPostsAsync()
    {
        return await _context.Posts
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Post?> GetByIdAsync(int postId)
    {
        return await _context.Posts
            .SingleOrDefaultAsync(p => p.PostID == postId);
    }

    public async Task AddPostAsync(Post post)
    {
        if (post.PostID != 0)
        {
            throw new ArgumentException(
                "PostID must be 0 when creating a new post.");
        }

        await _context.Posts.AddAsync(post);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> UpdatePostAsync(Post post)
    {
        var existingPost = await _context.Posts
            .SingleOrDefaultAsync(p =>
                p.PostID == post.PostID &&
                p.UserID == post.UserID);

        if (existingPost == null)
        {
            return false;
        }

        existingPost.Title = post.Title;
        existingPost.Text = post.Text;
        existingPost.CategoryID = post.CategoryID;

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeletePostAsync(int postId, int userId)
    {
        var post = await _context.Posts
            .SingleOrDefaultAsync(p =>
                p.PostID == postId &&
                p.UserID == userId);

        if (post == null)
        {
            return false;
        }

        _context.Posts.Remove(post);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<List<Post>> SearchByTitleAsync(string title)
    {
        return await _context.Posts
            .AsNoTracking()
            .Where(p => p.Title.Contains(title))
            .ToListAsync();
    }

    public async Task<List<Post>> SearchByCategoryAsync(int categoryId)
    {
        return await _context.Posts
            .AsNoTracking()
            .Where(p => p.CategoryID == categoryId)
            .ToListAsync();
    }
}