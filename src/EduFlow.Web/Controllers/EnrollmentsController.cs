using EduFlow.Web.Models;
using EduFlow.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace EduFlow.Web.Controllers;
[Authorize(Roles="Student")]
public class EnrollmentsController(IEnrollmentService enrollments) : Controller
{
    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(int courseId)
    {
        var id=User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if(string.IsNullOrEmpty(id))return Challenge();
        var result=await enrollments.EnrollAsync(id,courseId);TempData["Toast"]=result.Message;
        return RedirectToAction("Details","Courses",new{id=courseId});
    }
}