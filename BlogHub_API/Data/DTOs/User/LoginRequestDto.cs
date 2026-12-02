using System.ComponentModel.DataAnnotations;

namespace BlogHub_API.Data.DTOs.User;

public class LoginRequestDto
{
    [Required]
    public string UserName { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}
