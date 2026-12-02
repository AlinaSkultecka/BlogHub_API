using BlogHub_API.Core.Services.Interfaces;
using BlogHub_API.Data.DTOs.User;
using BlogHub_API.Data.Entities;
using BlogHub_API.Data.Interfaces;
using BlogHub_API.Infrastructure.Exceptions;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace BlogHub_API.Core.Services;

public class UserService : IUserService
{
    private readonly IUserRepo _repo;
    private readonly IConfiguration _configuration;
    private readonly IPasswordHasher<User> _passwordHasher;

    public UserService(
        IUserRepo repo,
        IConfiguration configuration,
        IPasswordHasher<User> passwordHasher)
    {
        _repo = repo;
        _configuration = configuration;
        _passwordHasher = passwordHasher;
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
        // Prevent registration with an existing username.
        var existingUser = await _repo.GetByUserNameAsync(
            dto.UserName);

        if (existingUser != null)
        {
            throw new ConflictException(
                "Username already exists.");
        }

        var user = new User
        {
            UserName = dto.UserName,
            Email = dto.Email
        };

        user.PasswordHash = _passwordHasher.HashPassword(
            user,
            dto.Password);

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
            user.PasswordHash = _passwordHasher.HashPassword(
                user,
                dto.Password);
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
        var user = await _repo.GetByUserNameAsync(
            request.UserName);

        if (user == null)
        {
            return null;
        }

        var verificationResult =
            _passwordHasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                request.Password);

        if (verificationResult == PasswordVerificationResult.Failed)
        {
            return null;
        }

        // Upgrade older hashes when required by the password hasher.
        if (verificationResult ==
            PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash = _passwordHasher.HashPassword(
                user,
                request.Password);

            await _repo.UpdateUserAsync(user);
        }

        return GenerateJwtToken(user.UserName, user.UserID);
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