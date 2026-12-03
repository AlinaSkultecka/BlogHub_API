using System.ComponentModel.DataAnnotations;

namespace BlogHub_API.Data.DTOs.User;

public class CreateUserDto
{
    [Required]
    [StringLength(60)]
    public string UserName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(100)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(60, MinimumLength = 8)]
    public string Password { get; set; } = string.Empty;
}