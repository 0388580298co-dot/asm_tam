using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
namespace EduFlow.Web.Models;
public class ApplicationUser : IdentityUser
{
    [Required, StringLength(120)] public string FullName { get; set; } = "";
    [StringLength(500)] public string? AvatarUrl { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}