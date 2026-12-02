using BlogHub_API.Core.Services.Interfaces;
using BlogHub_API.Data.DTOs.User;
using BlogHub_API.Extensions;
using BlogHub_API.Infrastructure.Exceptions;
using BlogHub_API.Infrastructure.Logging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlogHub_API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly IUserService _service;
    private readonly IBlobLoggingService _blobLogger;
    private readonly ILogger<UserController> _logger;

    public UserController(
        IUserService service,
        IBlobLoggingService blobLogger,
        ILogger<UserController> logger)
    {
        _service = service;
        _blobLogger = blobLogger;
        _logger = logger;
    }

    [HttpPost]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status409Conflict)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> AddUser(
        [FromBody] CreateUserDto dto)
    {
        await _service.AddAsync(dto);

        await _blobLogger.LogAsync(
            $"New user registered: {dto.UserName}");

        _logger.LogInformation(
            "New user registered: {UserName}.",
            dto.UserName);

        return StatusCode(StatusCodes.Status201Created);
    }

    [HttpPut]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UpdateUser(
        [FromBody] UpdateUserDto dto)
    {
        var userId = User.GetUserId();

        if (userId == null)
        {
            return Unauthorized();
        }

        if (userId.Value != dto.UserID)
        {
            return Forbid();
        }

        var updated = await _service.UpdateAsync(dto);

        if (!updated)
        {
            return NotFound();
        }

        await _blobLogger.LogAsync(
            $"User updated: {userId.Value}");

        _logger.LogInformation(
            "User {UserId} updated their account.",
            userId.Value);

        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DeleteUser(int id)
    {
        if (id <= 0)
        {
            throw new BadRequestException("Invalid user ID.");
        }

        var userId = User.GetUserId();

        if (userId == null)
        {
            return Unauthorized();
        }

        if (userId.Value != id)
        {
            return Forbid();
        }

        var deleted = await _service.DeleteAsync(id);

        if (!deleted)
        {
            return NotFound();
        }

        await _blobLogger.LogAsync(
            $"User deleted: {id}");

        _logger.LogInformation(
            "User {UserId} deleted their account.",
            id);

        return NoContent();
    }

    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Login(
        [FromBody] LoginRequestDto request)
    {
        var token = await _service.LoginAsync(request);

        if (token == null)
        {
            _logger.LogWarning("Failed login attempt.");

            return Unauthorized();
        }

        await _blobLogger.LogAsync(
            $"User logged in: {request.UserName}");

        _logger.LogInformation(
            "User {UserName} logged in.",
            request.UserName);

        return Ok(new { Token = token });
    }
}