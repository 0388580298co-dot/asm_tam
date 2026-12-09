using EduFlow.Web.Services;
using Microsoft.AspNetCore.Mvc;
namespace EduFlow.Web.Controllers;
public class HomeController(ICourseService courses) : Controller
{
    public async Task<IActionResult> Index(){var data=await courses.SearchAsync(null,null,1,8,true);return View(data.Items);}
    public IActionResult Error()=>View();
}