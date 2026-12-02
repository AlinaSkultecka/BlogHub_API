using BlogHub_API.Core.Services.Interfaces;
using BlogHub_API.Data.DTOs.Post;
using BlogHub_API.Extensions;
using BlogHub_API.Infrastructure.Logging;
using BlogHub_API.Infrastructure.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlogHub_API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PostController : ControllerBase
{
    private readonly IPostService _service;
    private readonly IBlobLoggingService _blobLogger;
    private readonly ILogger<PostController> _logger;

    public PostController(
        IPostService service,
        IBlobLoggingService blobLogger,
        ILogger<PostController> logger)
    {
        _service = service;
        _blobLogger = blobLogger;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(
        typeof(List<PostDto>),
        StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllPosts()
    {
        var posts = await _service.GetAllAsync();

        return Ok(posts);
    }

    [HttpPost]
    [ProducesResponseType(typeof(PostDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> AddPost(
        [FromBody] CreatePostDto dto)
    {
        var userId = User.GetUserId();

        if (userId == null)
        {
            return Unauthorized();
        }

        var createdPost = await _service.AddAsync(
            dto,
            userId.Value);

        _logger.LogInformation(
            "User {UserId} created post {PostId}.",
            userId.Value,
            createdPost.PostID);

        return StatusCode(
            StatusCodes.Status201Created,
            createdPost);
    }

    [HttpPut]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UpdatePost(
        [FromBody] UpdatePostDto dto)
    {
        var userId = User.GetUserId();

        if (userId == null)
        {
            return Unauthorized();
        }

        var updated = await _service.UpdateAsync(
            dto,
            userId.Value);

        if (!updated)
        {
            return Forbid();
        }

        await _blobLogger.LogAsync(
            $"User {userId.Value} updated post {dto.PostID}.");

        _logger.LogInformation(
            "User {UserId} updated post {PostId}.",
            userId.Value,
            dto.PostID);

        return Ok();
    }

    [HttpDelete("{postId}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> DeletePost(int postId)
    {
        var userId = User.GetUserId();

        if (userId == null)
        {
            return Unauthorized();
        }

        var deleted = await _service.DeleteAsync(
            postId,
            userId.Value);

        if (!deleted)
        {
            return Forbid();
        }

        await _blobLogger.LogAsync(
            $"User {userId.Value} deleted post {postId}.");

        _logger.LogInformation(
            "User {UserId} deleted post {PostId}.",
            userId.Value,
            postId);

        return NoContent();
    }

    [HttpGet("search/title")]
    [ProducesResponseType(typeof(List<PostDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> SearchByTitle(
        [FromQuery] string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new BadRequestException(
                "Title search term is required.");
        }

        var posts = await _service.SearchByTitleAsync(title);

        return Ok(posts);
    }

    [HttpGet("search/category")]
    [ProducesResponseType(typeof(List<PostDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> SearchByCategory(
        [FromQuery] int categoryId)
    {
        if (categoryId <= 0)
        {
            throw new BadRequestException(
                "Valid categoryId is required.");
        }

        var posts = await _service.SearchByCategoryAsync(categoryId);

        return Ok(posts);
    }
}