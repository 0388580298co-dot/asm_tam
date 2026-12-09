using EduFlow.Web.Data;
using EduFlow.Web.Models;
using EduFlow.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace EduFlow.Web.Controllers;
public class CoursesController(ICourseService service,ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? q,int? category,int page=1)
    {
        page=Math.Max(1,page);var result=await service.SearchAsync(q,category,page,9,true);
        ViewBag.Query=q;ViewBag.Category=category;ViewBag.Page=page;ViewBag.Total=result.Total;ViewBag.Categories=await db.Categories.AsNoTracking().ToListAsync();
        return View(result.Items);
    }
    public async Task<IActionResult> Details(int id){var item=await service.GetAsync(id);return item is null?NotFound():View(item);}
    [Authorize(Roles="Admin,Mentor"),HttpGet]
    public async Task<IActionResult> Create(){ViewBag.Categories=await db.Categories.ToListAsync();return View();}
    [Authorize(Roles="Admin,Mentor"),HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Course model){if(!ModelState.IsValid){ViewBag.Categories=await db.Categories.ToListAsync();return View(model);}model.MentorId=User.IsInRole("Mentor")?User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value:null;await service.CreateAsync(model);TempData["Toast"]="Đã tạo khóa học.";return RedirectToAction(nameof(Index));}
    [Authorize(Roles="Admin,Mentor"),HttpGet]
    public async Task<IActionResult> Edit(int id){var c=await service.GetAsync(id);if(c is null)return NotFound();ViewBag.Categories=await db.Categories.ToListAsync();return View(c);}
    [Authorize(Roles="Admin,Mentor"),HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id,Course model){if(!ModelState.IsValid){ViewBag.Categories=await db.Categories.ToListAsync();return View(model);}if(!await service.UpdateAsync(id,model))return NotFound();TempData["Toast"]="Đã cập nhật khóa học.";return RedirectToAction(nameof(Index));}
    [Authorize(Roles="Admin"),HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id){var ok=await service.DeleteAsync(id);TempData["Toast"]=ok?"Đã xóa khóa học.":"Không thể xóa khóa học đã có học viên.";return RedirectToAction(nameof(Index));}
}