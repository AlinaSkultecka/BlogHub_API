using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace BlogHub_API.Data.Entities
{
    public class Category
    {
        [Key]
        public int CategoryID { get; set; }

        [Required]
        [StringLength(50)]
        public string CategoryName { get; set; } = string.Empty;

        [JsonIgnore]
        public List<Post> Posts { get; set; } = new();
    }
}
