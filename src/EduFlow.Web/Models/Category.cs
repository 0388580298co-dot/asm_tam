using System.ComponentModel.DataAnnotations;
namespace EduFlow.Web.Models;
public class Category
{
    public int Id { get; set; }
    [Required, StringLength(80)] public string Name { get; set; } = "";
    [StringLength(300)] public string? Description { get; set; }
    public ICollection<Course> Courses { get; set; } = new List<Course>();
}