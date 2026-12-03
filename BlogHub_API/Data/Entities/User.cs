using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace BlogHub_API.Data.Entities;

public class User
{
    [Key]
    public int UserID { get; set; }

    [Required]
    [StringLength(60)]
    public string UserName { get; set; } = string.Empty;

    [Required]
    [StringLength(256)]
    [JsonIgnore]
    public string PasswordHash { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Email { get; set; } = string.Empty;

    public List<Post> Posts { get; set; } = new();

    public List<Comment> Comments { get; set; } = new();
}