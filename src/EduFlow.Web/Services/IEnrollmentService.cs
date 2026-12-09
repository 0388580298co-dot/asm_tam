using EduFlow.Web.Models;
namespace EduFlow.Web.Services;
public interface IEnrollmentService { Task<(bool Ok,string Message)> EnrollAsync(string studentId,int courseId); }