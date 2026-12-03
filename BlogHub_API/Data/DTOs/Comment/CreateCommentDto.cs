using System.ComponentModel.DataAnnotations;

namespace BlogHub_API.Data.DTOs.Comment;

public class CreateCommentDto
{
    [Required]
    [StringLength(200)]
    public string Text { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int PostID { get; set; }
}