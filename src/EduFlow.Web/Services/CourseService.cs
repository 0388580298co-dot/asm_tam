using EduFlow.Web.Data;
using EduFlow.Web.Models;
using Microsoft.EntityFrameworkCore;
namespace EduFlow.Web.Services;
public class CourseService(ApplicationDbContext db) : ICourseService
{
    public async Task<(IReadOnlyList<Course> Items,int Total)> SearchAsync(string? q,int? category,int page,int pageSize,bool publishedOnly)
    {
        var query=db.Courses.AsNoTracking().Include(x=>x.Category).Include(x=>x.Mentor).AsQueryable();
        if(publishedOnly) query=query.Where(x=>x.IsPublished);
        if(!string.IsNullOrWhiteSpace(q)) query=query.Where(x=>x.Title.Contains(q)||x.Description.Contains(q));
        if(category.HasValue) query=query.Where(x=>x.CategoryId==category);
        var total=await query.CountAsync();
        var items=await query.OrderByDescending(x=>x.CreatedAt).Skip((page-1)*pageSize).Take(pageSize).ToListAsync();
        return (items,total);
    }
    public Task<Course?> GetAsync(int id)=>db.Courses.Include(x=>x.Category).FirstOrDefaultAsync(x=>x.Id==id);
    public async Task<Course> CreateAsync(Course course){db.Courses.Add(course);await db.SaveChangesAsync();return course;}
    public async Task<bool> UpdateAsync(int id,Course input){var c=await db.Courses.FindAsync(id);if(c is null)return false;c.Title=input.Title;c.Description=input.Description;c.Price=input.Price;c.DurationHours=input.DurationHours;c.CategoryId=input.CategoryId;c.ImageUrl=input.ImageUrl;c.IsPublished=input.IsPublished;await db.SaveChangesAsync();return true;}
    public async Task<bool> DeleteAsync(int id){var c=await db.Courses.FindAsync(id);if(c is null)return false;if(await db.Enrollments.AnyAsync(x=>x.CourseId==id))return false;db.Courses.Remove(c);await db.SaveChangesAsync();return true;}
}