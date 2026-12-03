using System.ComponentModel.DataAnnotations;

namespace BlogHub_API.Data.DTOs.Category;

public class CreateCategoryDto
{
    [Required]
    [StringLength(50)]
    public string CategoryName { get; set; } = string.Empty;
}