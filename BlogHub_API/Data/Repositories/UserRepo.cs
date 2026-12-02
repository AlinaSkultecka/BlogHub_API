using BlogHub_API.Data.Entities;
using BlogHub_API.Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BlogHub_API.Data.Repositories;

public class UserRepo : IUserRepo
{
    private readonly AppDbContext _context;

    public UserRepo(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddUserAsync(User user)
    {
        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteUserAsync(int id)
    {
        var user = await _context.Users
            .Include(u => u.Comments)
            .Include(u => u.Posts)
            .SingleOrDefaultAsync(u => u.UserID == id);

        if (user == null)
        {
            return;
        }

        // Remove dependent comments because cascade delete is disabled.
        _context.Comments.RemoveRange(user.Comments);
        _context.Posts.RemoveRange(user.Posts);
        _context.Users.Remove(user);

        await _context.SaveChangesAsync();
    }

    public async Task<List<User>> GetAllUsersAsync()
    {
        return await _context.Users
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        return await _context.Users
            .SingleOrDefaultAsync(u => u.UserID == id);
    }

    public async Task UpdateUserAsync(User userUpdated)
    {
        var existingUser = await _context.Users
            .SingleOrDefaultAsync(u =>
                u.UserID == userUpdated.UserID);

        if (existingUser == null)
        {
            return;
        }

        _context.Entry(existingUser)
            .CurrentValues.SetValues(userUpdated);

        await _context.SaveChangesAsync();
    }

    public async Task<int> LoginAsync(string userName, string password)
    {
        var user = await _context.Users
            .SingleOrDefaultAsync(u =>
                u.UserName == userName &&
                u.Password == password);

        return user?.UserID ?? -1;
    }
}
