namespace BlogHub_API.Data.DTOs.User;

public class UserResponseDto
{
    public int UserID { get; set; }
    public string Email { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
}