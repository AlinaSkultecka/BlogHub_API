namespace BlogHub_API.Data.DTOs.Comment;

public class CommentResponseDto
{
    public int CommentID { get; set; }
    public string Text { get; set; } = string.Empty;
    public int PostID { get; set; }
    public int UserID { get; set; }
}
