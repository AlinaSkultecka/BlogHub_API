using BlogHub_API.Data.Entities;

namespace BlogHub_API.Data.Interfaces
{
    public interface IUserRepo
    {
        Task<List<User>> GetAllUsersAsync();
        Task<User?> GetByIdAsync(int id);

        Task AddUserAsync(User user);
        Task UpdateUserAsync(User user);
        Task DeleteUserAsync(int id);

        Task<int> LoginAsync(string userName, string password);
    }
}
