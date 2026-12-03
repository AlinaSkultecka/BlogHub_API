using BlogHub_API.Data.Entities;
using BlogHub_API.Data.Interfaces;
using BlogHub_API.Infrastructure.Exceptions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace BlogHub_API.Data.Repositories;

public class UserRepo : IUserRepo
{
    private readonly AppDbContext _context;

    public UserRepo(AppDbContext context)
    {
        _context = context;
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

    public async Task<User?> GetByUserNameAsync(string userName)
    {
        return await _context.Users
            .SingleOrDefaultAsync(u => u.UserName == userName);
    }

    public async Task AddUserAsync(User user)
    {
        await _context.Users.AddAsync(user);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is SqlException sqlException
                  && sqlException.Number == 2601
                  && sqlException.Message.Contains(
                      "IX_Users_UserName",
                      StringComparison.Ordinal))
        {
            // Remove the failed entity from change tracking.
            _context.Entry(user).State = EntityState.Detached;

            // Convert the database error into an application exception.
            throw new ConflictException(
                "Username already exists.");
        }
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
}
