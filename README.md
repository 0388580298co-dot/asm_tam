# EduFlow — Nền tảng quản lý học tập

Đồ án ASP.NET Core 8 MVC + REST API cho FPT Polytechnic.

## Phạm vi
EduFlow quản lý khóa học, danh mục, giảng viên, học viên và đăng ký học. Vai trò: Admin, Mentor, Student. Giao diện MVC dùng Bootstrap 5; API JSON dùng ASP.NET Core controllers. Xác thực web dùng ASP.NET Core Identity cookie; API được bảo vệ bằng authorization policy/cookie trong phiên bản nền tảng này. Không bật JWT/refresh-token giả lập.

## Công nghệ
- .NET 8, ASP.NET Core MVC, Web API
- EF Core 8, SQL Server, ASP.NET Core Identity
- Bootstrap 5, JavaScript, Chart.js
- xUnit cho unit/integration tests

## Cấu trúc
- `src/EduFlow.Web`: MVC, API, Identity, middleware, static assets
- `tests/EduFlow.Tests`: kiểm thử
- `docs`: database, API, test cases, test report, AI report

## Yêu cầu môi trường
.NET SDK 8.0+, SQL Server 2019+ hoặc LocalDB, Visual Studio 2022.

## Cấu hình và chạy
1. Sao chép `src/EduFlow.Web/appsettings.Development.example.json` thành `appsettings.Development.json`.
2. Chỉnh `ConnectionStrings:DefaultConnection` theo SQL Server của máy.
3. Trong thư mục gốc chạy:
   ```bash
   dotnet restore EduFlow.sln
   dotnet run --project src/EduFlow.Web
   ```
4. Mở URL HTTPS được in ở terminal.

Ứng dụng tạo schema bằng EF Core EnsureCreated và dữ liệu mẫu khi chạy. Đây là chế độ khởi tạo thuận tiện cho lần chạy đầu; migration lịch sử chưa được sinh trong repository. Khi chuyển sang migration có quản lý phiên bản, hãy tạo InitialCreate bằng EF CLI trên database mới và chuyển startup sang Database.MigrateAsync. Tài khoản demo được tạo bằng biến môi trường `EDUFLOW_ADMIN_EMAIL`, `EDUFLOW_ADMIN_PASSWORD`, `EDUFLOW_MENTOR_EMAIL`, `EDUFLOW_MENTOR_PASSWORD`, `EDUFLOW_STUDENT_EMAIL`, `EDUFLOW_STUDENT_PASSWORD`. Hãy đặt mật khẩu mạnh trước khi chạy; không có mật khẩu mặc định ghi cứng.

## Kiểm thử
```bash
dotnet test EduFlow.sln
```
Xem [TEST_CASES](docs/TEST_CASES.md), [TEST_REPORT](docs/TEST_REPORT.md), [DATABASE](docs/DATABASE.md), [API_DOCUMENTATION](docs/API_DOCUMENTATION.md).

## Lưu ý nghiệm thu
Không tuyên bố SQL Server, build, test hoặc triển khai đã thành công nếu chưa chạy trên máy có .NET SDK và SQL Server. Thanh toán không thuộc phạm vi; nghiệp vụ chính là đăng ký khóa học và quản lý ghi danh.

## Hướng dẫn chạy nhanh và tài khoản demo
Xem hướng dẫn đầy đủ tại [docs/HUONG_DAN_CHAY.md](docs/HUONG_DAN_CHAY.md). Tài khoản demo được tạo qua biến môi trường trước khi chạy; không có mật khẩu admin mặc định ghi cứng trong source.
