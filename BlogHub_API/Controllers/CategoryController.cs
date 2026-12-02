using BlogHub_API.Core.Services.Interfaces;
using BlogHub_API.Data.DTOs.Category;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace BlogHub_API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoryController : ControllerBase
{
    private readonly ICategoryService _service;

    public CategoryController(ICategoryService service)
    {
        _service = service;
    }

    [HttpGet]
    [SwaggerOperation(Summary = "Get all categories")]
    [ProducesResponseType(
        typeof(List<CategoryResponseDto>),
        StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var categories = await _service.GetAllAsync();

        return Ok(categories);
    }

    [HttpGet("counts")]
    [SwaggerOperation(Summary = "Get category post counts")]
    [ProducesResponseType(
        typeof(List<CategoryCountDto>),
        StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCounts()
    {
        var counts = await _service.GetCountsAsync();

        return Ok(counts);
    }

    [HttpPost]
    [SwaggerOperation(Summary = "Create a category")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Add(
        [FromBody] CreateCategoryDto dto)
    {
        await _service.AddCategoryAsync(dto);

        return StatusCode(StatusCodes.Status201Created);
    }
}