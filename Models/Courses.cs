using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorInterview.Models;

public class Courses
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string UserId { get; set; } = string.Empty;
    public string CourseTitle { get; set; } = string.Empty;
    public string CourseCode { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? CategoryId { get; set; }
    public int? LevelId { get; set; }
    public int? LanguageId { get; set; }
    public decimal Price { get; set; }
    public string? ImageUrl { get; set; }

    [ForeignKey("UserId")]
    public User? User { get; set; }

    [ForeignKey("LevelId")]
    public Level? Level { get; set; }
    
    [ForeignKey("LanguageId")]
    public Language? Language { get; set; }
}
