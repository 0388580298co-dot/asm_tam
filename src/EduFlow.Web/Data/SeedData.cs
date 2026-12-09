using EduFlow.Web.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
namespace EduFlow.Web.Data;
public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        var roles = services.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in new[] { "Admin", "Mentor", "Student" })
            if (!await roles.RoleExistsAsync(role)) await roles.CreateAsync(new IdentityRole(role));
        var users = services.GetRequiredService<UserManager<ApplicationUser>>();
        await EnsureUser(users, "EDUFLOW_ADMIN_EMAIL", "EDUFLOW_ADMIN_PASSWORD", "Quản trị viên", "Admin");
        await EnsureUser(users, "EDUFLOW_MENTOR_EMAIL", "EDUFLOW_MENTOR_PASSWORD", "Giảng viên mẫu", "Mentor");
        await EnsureUser(users, "EDUFLOW_STUDENT_EMAIL", "EDUFLOW_STUDENT_PASSWORD", "Học viên mẫu", "Student");
        var db = services.GetRequiredService<ApplicationDbContext>();
        if (!await db.Categories.AnyAsync())
        {
            var names = new[] { "Lập trình Web", "Cơ sở dữ liệu", "Thiết kế UI/UX", "Marketing số", "Kỹ năng mềm" };
            db.Categories.AddRange(names.Select((n,i)=>new Category { Name=n, Description=$"Nhóm khóa học {n}" }));
            await db.SaveChangesAsync();
        }
        if (!await db.Courses.AnyAsync())
        {
            var cats = await db.Categories.OrderBy(x=>x.Id).ToListAsync();
            var titles = new[] {
              "HTML CSS từ cơ bản đến thực hành","JavaScript nền tảng","ASP.NET Core MVC thực chiến","C# hướng đối tượng","SQL Server căn bản",
              "Thiết kế giao diện Figma","Responsive Web Design","RESTful API với .NET","Entity Framework Core","Kiểm thử phần mềm",
              "Git và GitHub cho nhóm","Bootstrap 5 thực hành","JavaScript nâng cao","LINQ và truy vấn dữ liệu","Phân tích thiết kế hệ thống",
              "UX Research nhập môn","Thiết kế Landing Page","SEO On-page","Content Marketing","Quản trị dự án Agile",
              "Kỹ năng thuyết trình","Giao tiếp chuyên nghiệp","Excel cho văn phòng","PowerPoint chuyên nghiệp","Tư duy giải quyết vấn đề",
              "Node.js nhập môn","React cơ bản","TypeScript căn bản","Bảo mật ứng dụng web","Docker cho lập trình viên",
              "Clean Code C#","Unit Testing với xUnit","Integration Testing API","Thiết kế Database","Stored Procedure SQL",
              "Phân tích yêu cầu","UML Use Case","Scrum thực hành","Portfolio cho Developer","Triển khai website IIS"
            };
            for (var i=0;i<titles.Length;i++)
                db.Courses.Add(new Course { Title=titles[i], Description=$"Khóa học {titles[i]} với bài tập thực hành, ví dụ gần thực tế và nội dung dành cho người học.", Price=199000+i*25000, DurationHours=12+i%8*3, CategoryId=cats[i%cats.Count].Id, IsPublished=true });
            await db.SaveChangesAsync();
        }
    }
    private static async Task EnsureUser(UserManager<ApplicationUser> users,string emailKey,string passwordKey,string name,string role)
    {
        var email=Environment.GetEnvironmentVariable(emailKey);
        var password=Environment.GetEnvironmentVariable(passwordKey);
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password)) return;
        var user=await users.FindByEmailAsync(email);
        if (user is null)
        {
            user=new ApplicationUser { UserName=email, Email=email, EmailConfirmed=true, FullName=name };
            var result=await users.CreateAsync(user,password);
            if (!result.Succeeded) throw new InvalidOperationException(string.Join("; ",result.Errors.Select(e=>e.Description)));
        }
        if (!await users.IsInRoleAsync(user,role)) await users.AddToRoleAsync(user,role);
    }
}