using BlogHub_API.Data.DTOs.User;

namespace BlogHub_API.Core.Services.Interfaces
{
    public interface IUserService
    {
        Task<List<UserResponseDto>> GetAllAsync();
        
        Task AddAsync(CreateUserDto dto);
        Task<bool> UpdateAsync(UpdateUserDto dto);
        Task<bool> DeleteAsync(int id);
        
        Task<string?> LoginAsync(LoginRequestDto request);
    }
}
