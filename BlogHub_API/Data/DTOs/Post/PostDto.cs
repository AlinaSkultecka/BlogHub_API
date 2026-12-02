namespace BlogHub_API.Data.DTOs.Post;

public class PostDto
{
    public int PostID { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public int CategoryID { get; set; }
    public int UserID { get; set; }
}
