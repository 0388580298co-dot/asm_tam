using System.ComponentModel.DataAnnotations;
namespace EduFlow.Web.Models;
public class Course
{
    public int Id { get; set; }
    [Required, StringLength(160)] public string Title { get; set; } = "";
    [Required, StringLength(2000)] public string Description { get; set; } = "";
    [Range(0, 100000000)] public decimal Price { get; set; }
    [Range(1, 500)] public int DurationHours { get; set; } = 20;
    [StringLength(500)] public string? ImageUrl { get; set; }
    public bool IsPublished { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int CategoryId { get; set; }
    public Category? Category { get; set; }
    public string? MentorId { get; set; }
    public ApplicationUser? Mentor { get; set; }
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}