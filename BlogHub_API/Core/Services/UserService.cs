using BlogHub_API.Core.Services.Interfaces;
using BlogHub_API.Data.DTOs.User;
using BlogHub_API.Data.Entities;
using BlogHub_API.Data.Interfaces;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace BlogHub_API.Core.Services;

public class UserService : IUserService
{
    private readonly IUserRepo _repo;
    private readonly IConfiguration _configuration;

    public UserService(
        IUserRepo repo,
        IConfiguration configuration)
    {
        _repo = repo;
        _configuration = configuration;
    }

    public async Task<List<UserResponseDto>> GetAllAsync()
    {
        var users = await _repo.GetAllUsersAsync();

        return users.Select(u => new UserResponseDto
        {
            UserID = u.UserID,
            Email = u.Email,
            UserName = u.UserName
        }).ToList();
    }

    public async Task AddAsync(CreateUserDto dto)
    {
        var user = new User
        {
            UserName = dto.UserName,
            Email = dto.Email,
            Password = dto.Password
        };

        await _repo.AddUserAsync(user);
    }

    public async Task<bool> UpdateAsync(UpdateUserDto dto)
    {
        var user = await _repo.GetByIdAsync(dto.UserID);

        if (user == null)
        {
            return false;
        }

        user.Email = dto.Email;

        if (!string.IsNullOrWhiteSpace(dto.Password))
        {
            user.Password = dto.Password;
        }

        await _repo.UpdateUserAsync(user);

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var user = await _repo.GetByIdAsync(id);

        if (user == null)
        {
            return false;
        }

        await _repo.DeleteUserAsync(id);

        return true;
    }

    public async Task<string?> LoginAsync(LoginRequestDto request)
    {
        var userId = await _repo.LoginAsync(
            request.UserName,
            request.Password);

        if (userId == -1)
        {
            return null;
        }

        return GenerateJwtToken(request.UserName, userId);
    }

    private string GenerateJwtToken(string userName, int userId)
    {
        var jwtSettings = _configuration.GetSection("Jwt");

        var secret = jwtSettings["Key"];

        if (string.IsNullOrWhiteSpace(secret))
        {
            throw new InvalidOperationException(
                "JWT secret key is missing.");
        }

        var claims = new[]
        {
            new Claim(ClaimTypes.Name, userName),
            new Claim("UserID", userId.ToString())
        };

        var securityKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(secret));

        var signingCredentials = new SigningCredentials(
            securityKey,
            SecurityAlgorithms.HmacSha256);

        var expiresInMinutes =
            jwtSettings.GetValue<int>("ExpiresInMinutes");

        if (expiresInMinutes <= 0)
        {
            throw new InvalidOperationException(
                "JWT expiration time must be greater than zero.");
        }

        var token = new JwtSecurityToken(
            issuer: jwtSettings["Issuer"],
            audience: jwtSettings["Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expiresInMinutes),
            signingCredentials: signingCredentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}