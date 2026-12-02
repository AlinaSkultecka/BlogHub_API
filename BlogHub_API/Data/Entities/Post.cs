using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace BlogHub_API.Data.Entities;

public class Post
{
    [Key]
    public int PostID { get; set; }

    [Required]
    [StringLength(50)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Text { get; set; } = string.Empty;

    public int UserID { get; set; }

    public int CategoryID { get; set; }

    [JsonIgnore]
    public User? User { get; set; }

    [JsonIgnore]
    public Category? Category { get; set; }

    [JsonIgnore]
    public List<Comment> Comments { get; set; } = new();
}
