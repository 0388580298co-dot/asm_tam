# GHI CHÚ DỰ ÁN — HƯỚNG DẪN CHẠY EDUFLOW

> Dành cho máy Windows + Visual Studio 2022. Hướng dẫn dưới đây dùng LocalDB có sẵn trong Visual Studio. Nếu máy dùng SQL Server Express, xem phần 3.

## 1. Cài đặt cần thiết
- Visual Studio 2022, workload **ASP.NET and web development**.
- .NET 8 SDK.
- SQL Server LocalDB (có thể cài cùng Visual Studio).
- Git (nếu clone dự án).

## 2. Tải và mở dự án
1. Mở PowerShell hoặc Terminal.
2. Chạy:
   ```powershell
   git clone https://github.com/0388580298co-dot/asm_tam.git
   cd asm_tam
   ```
3. Mở file `EduFlow.sln` bằng Visual Studio 2022.
4. Trong Solution Explorer, đặt `EduFlow.Web` làm **Startup Project**.

## 3. Cấu hình SQL Server
Mặc định `src/EduFlow.Web/appsettings.json` đang dùng LocalDB:
```
Server=(localdb)\\MSSQLLocalDB;Database=EduFlowDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true
```
Nếu dùng SQL Server Express, đổi thành:
```
Server=.\\SQLEXPRESS;Database=EduFlowDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true
```
Đảm bảo dịch vụ SQL Server/LocalDB đã được cài và chạy. Ứng dụng hiện dùng EF Core `EnsureCreatedAsync()` để tạo database và schema khi chạy lần đầu; chưa sử dụng migration có version.

## 4. Tạo tài khoản đăng nhập mẫu
Mở **PowerShell tại thư mục gốc dự án**. Chạy toàn bộ các lệnh dưới đây trong cùng cửa sổ PowerShell trước khi khởi chạy website:

```powershell
$env:EDUFLOW_ADMIN_EMAIL = "admin@eduflow.local"
$env:EDUFLOW_ADMIN_PASSWORD = "Admin@EduFlow2026!"
$env:EDUFLOW_MENTOR_EMAIL = "mentor@eduflow.local"
$env:EDUFLOW_MENTOR_PASSWORD = "Mentor@EduFlow2026!"
$env:EDUFLOW_STUDENT_EMAIL = "student@eduflow.local"
$env:EDUFLOW_STUDENT_PASSWORD = "Student@EduFlow2026!"
```

Sau khi website chạy và seed thành công, đăng nhập bằng:

| Vai trò | Email | Mật khẩu |
|---|---|---|
| Quản trị viên (Admin) | `admin@eduflow.local` | `Admin@EduFlow2026!` |
| Giảng viên (Mentor) | `mentor@eduflow.local` | `Mentor@EduFlow2026!` |
| Học viên (Student) | `student@eduflow.local` | `Student@EduFlow2026!` |

**Lưu ý quan trọng:** Đây là thông tin mẫu do bạn đặt qua biến môi trường theo lệnh trên, không phải mật khẩu mặc định được ghi cứng trong mã nguồn. Nếu không chạy các lệnh cấu hình này, SeedData không tạo các tài khoản demo. Không dùng các mật khẩu mẫu này trên website công khai.

## 5. Chạy bằng Terminal
Vẫn trong thư mục gốc và cùng cửa sổ PowerShell đã đặt biến môi trường:

```powershell
dotnet restore EduFlow.sln
dotnet build EduFlow.sln
dotnet run --project src/EduFlow.Web
```
Mở địa chỉ HTTPS/HTTP được in trong cửa sổ Terminal (thường là `https://localhost:xxxx`). Giữ cửa sổ Terminal mở trong lúc sử dụng website.

## 6. Chạy bằng Visual Studio 2022
1. Để tạo tài khoản demo, cần đặt 6 biến môi trường trong cấu hình chạy của Visual Studio:
   - Mở **Project > EduFlow.Web Properties > Debug** (hoặc **Open debug launch profiles UI**).
   - Thêm các biến `EDUFLOW_ADMIN_EMAIL`, `EDUFLOW_ADMIN_PASSWORD`, `EDUFLOW_MENTOR_EMAIL`, `EDUFLOW_MENTOR_PASSWORD`, `EDUFLOW_STUDENT_EMAIL`, `EDUFLOW_STUDENT_PASSWORD` với giá trị ở mục 4 vào Environment variables.
2. Chọn profile `https` hoặc `http`.
3. Nhấn **F5** (debug) hoặc **Ctrl+F5** (không debug).
4. Website mở trên trình duyệt. Nếu không tự mở, copy URL được in trong cửa sổ Output/terminal.

## 7. Kiểm tra nhanh các chức năng
- Trang chủ: `/`
- Danh sách khóa học: `/Courses`
- Đăng nhập: `/Account/Login`
- Đăng ký tài khoản học viên: `/Account/Register`
- Hồ sơ: `/Account/Profile` (cần đăng nhập)
- Quản trị: `/Admin` (cần role Admin)
- Swagger trong Development: `/swagger`
- API danh sách khóa học: `/api/courses`

Dữ liệu mẫu hiện có 5 danh mục và 40 khóa học. Tài khoản mới tự đăng ký sẽ nhận role Student.

## 8. Chạy kiểm thử
Từ thư mục gốc:
```powershell
dotnet test EduFlow.sln
```
Xem danh sách test tại `docs/TEST_CASES.md`. Test case trong tài liệu ban đầu ở trạng thái **Not Run**; chỉ cập nhật Pass/Fail sau khi thực sự chạy và ghi nhận kết quả.

## 9. Lỗi thường gặp
- **Không kết nối được LocalDB:** kiểm tra đã cài SQL Server Express LocalDB; mở terminal chạy `sqllocaldb info` để kiểm tra instance `MSSQLLocalDB`.
- **Login demo không được:** kiểm tra đã đặt đúng 6 biến môi trường trước khi chạy; kiểm tra log lúc khởi động để xem lỗi tạo user/seed.
- **Đổi mật khẩu demo:** đổi giá trị biến môi trường và xử lý tài khoản hiện có trong database; SeedData chỉ tạo user nếu email chưa tồn tại, không tự reset mật khẩu user cũ.
- **Port đang được sử dụng:** dừng tiến trình website cũ hoặc đổi URL trong `Properties/launchSettings.json`.
- **Database cũ sai schema:** sao lưu dữ liệu trước. Với dữ liệu học thử có thể xóa database `EduFlowDb` trong SQL Server Object Explorer rồi chạy lại để EnsureCreated tạo mới. Không xóa database có dữ liệu cần giữ.

## 10. Ghi chú trạng thái kỹ thuật
- Website sử dụng ASP.NET Core Identity cookie authentication cho giao diện web.
- API hiện là API đọc khóa học; JWT/Refresh Token chưa được triển khai.
- Database hiện khởi tạo bằng `EnsureCreatedAsync()`; chưa có migration lịch sử.
- Chưa xác nhận build/test/SQL Server trên máy người dùng. Hãy chạy các lệnh ở mục 5 và 8 để kiểm chứng trước khi báo cáo giảng viên.
