namespace BlogHub_API.Data.DTOs.Category;

public class CategoryCountDto
{
    public int CategoryID { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public int PostCount { get; set; }
}