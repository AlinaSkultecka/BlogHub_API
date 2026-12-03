using System.ComponentModel.DataAnnotations;

namespace BlogHub_API.Data.DTOs.User;

public class UpdateUserDto
{
    [Range(1, int.MaxValue)]
    public int UserID { get; set; }

    [Required]
    [EmailAddress]
    [StringLength(100)]
    public string Email { get; set; } = string.Empty;

    [StringLength(60, MinimumLength = 8)]
    public string? Password { get; set; }
}
