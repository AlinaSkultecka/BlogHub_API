using System.ComponentModel.DataAnnotations;

namespace BlogHub_API.Data.DTOs.Post;

public class UpdatePostDto
{
    public int PostID { get; set; }

    [Required]
    [StringLength(50, MinimumLength = 3)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MinLength(3)]
    public string Text { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int CategoryID { get; set; }
}