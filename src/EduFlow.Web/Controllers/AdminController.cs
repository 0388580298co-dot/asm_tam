using EduFlow.Web.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace EduFlow.Web.Controllers;
[Authorize(Roles="Admin")]
public class AdminController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        ViewBag.CourseCount=await db.Courses.CountAsync();
        ViewBag.StudentCount=await db.Users.CountAsync();
        ViewBag.EnrollmentCount=await db.Enrollments.CountAsync();
        ViewBag.CategoryCount=await db.Categories.CountAsync();
        ViewBag.Recent=await db.Enrollments.AsNoTracking().Include(x=>x.Student).Include(x=>x.Course).OrderByDescending(x=>x.EnrolledAt).Take(8).ToListAsync();
        return View();
    }
}