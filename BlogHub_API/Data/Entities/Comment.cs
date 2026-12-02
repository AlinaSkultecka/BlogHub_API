using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace BlogHub_API.Data.Entities;

public class Comment
{
    [Key]
    public int CommentID { get; set; }

    [Required]
    [StringLength(200)]
    public string Text { get; set; } = string.Empty;

    public int UserID { get; set; }

    public int PostID { get; set; }

    [JsonIgnore]
    public User? User { get; set; }

    [JsonIgnore]
    public Post? Post { get; set; }
}