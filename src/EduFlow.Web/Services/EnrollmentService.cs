using EduFlow.Web.Data;
using EduFlow.Web.Models;
using Microsoft.EntityFrameworkCore;
namespace EduFlow.Web.Services;
public class EnrollmentService(ApplicationDbContext db) : IEnrollmentService
{
    public async Task<(bool Ok,string Message)> EnrollAsync(string studentId,int courseId)
    {
        if(!await db.Users.AnyAsync(x=>x.Id==studentId&&x.IsActive)) return (false,"Tài khoản không tồn tại hoặc đã khóa.");
        if(!await db.Courses.AnyAsync(x=>x.Id==courseId&&x.IsPublished)) return (false,"Khóa học không tồn tại hoặc chưa mở.");
        if(await db.Enrollments.AnyAsync(x=>x.StudentId==studentId&&x.CourseId==courseId)) return (false,"Bạn đã đăng ký khóa học này.");
        db.Enrollments.Add(new Enrollment { StudentId=studentId,CourseId=courseId,Status=EnrollmentStatus.Active });
        await db.SaveChangesAsync(); return (true,"Đăng ký khóa học thành công.");
    }
}