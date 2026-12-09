using EduFlow.Web.Services;
using Microsoft.AspNetCore.Mvc;
namespace EduFlow.Web.Controllers.Api;
[ApiController,Route("api/courses")]
public class CoursesApiController(ICourseService courses) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery]string? q,[FromQuery]int? category,[FromQuery]int page=1,[FromQuery]int pageSize=10)
    {
        page=Math.Max(1,page);pageSize=Math.Clamp(pageSize,1,50);
        var result=await courses.SearchAsync(q,category,page,pageSize,true);
        return Ok(new { result.Total,Page=page,PageSize=pageSize,Items=result.Items.Select(x=>new {x.Id,x.Title,x.Description,x.Price,x.DurationHours,Category=x.Category?.Name,x.ImageUrl}) });
    }
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id){var c=await courses.GetAsync(id);return c is null?NotFound():Ok(new {c.Id,c.Title,c.Description,c.Price,c.DurationHours,Category=c.Category?.Name,c.ImageUrl});}
}