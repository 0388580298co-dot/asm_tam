using EduFlow.Web.Models;
namespace EduFlow.Web.Services;
public interface ICourseService
{
    Task<(IReadOnlyList<Course> Items,int Total)> SearchAsync(string? q,int? category,int page,int pageSize,bool publishedOnly);
    Task<Course?> GetAsync(int id);
    Task<Course> CreateAsync(Course course);
    Task<bool> UpdateAsync(int id,Course input);
    Task<bool> DeleteAsync(int id);
}