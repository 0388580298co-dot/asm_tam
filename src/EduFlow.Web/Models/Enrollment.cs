using System.ComponentModel.DataAnnotations;
namespace EduFlow.Web.Models;
public class Enrollment
{
    public int Id { get; set; }
    public string StudentId { get; set; } = "";
    public ApplicationUser? Student { get; set; }
    public int CourseId { get; set; }
    public Course? Course { get; set; }
    public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;
    public EnrollmentStatus Status { get; set; } = EnrollmentStatus.Pending;
    [Range(0,100)] public int ProgressPercent { get; set; }
}
public enum EnrollmentStatus { Pending, Active, Completed, Cancelled }