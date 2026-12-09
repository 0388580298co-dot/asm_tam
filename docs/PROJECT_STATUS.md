# Trạng thái triển khai

## Đã tạo trong repository
- Solution .NET 8, MVC và REST API.
- ASP.NET Core Identity, vai trò Admin/Mentor/Student, cookie authentication.
- Entities Category/Course/Enrollment, DbContext, index và ràng buộc ghi danh duy nhất.
- Seed 5 danh mục và 40 khóa học; tài khoản mẫu cấu hình qua biến môi trường.
- Trang chủ, tìm kiếm/lọc khóa học, chi tiết, tạo/sửa/xóa theo role.
- Đăng ký, đăng nhập, đăng xuất, hồ sơ cá nhân.
- Quy trình ghi danh, API GET danh sách/chi tiết.
- Dashboard thống kê cơ bản, xUnit validation tests và tài liệu.

## Chưa được xác minh hoặc cần phát triển thêm trước nghiệm thu
- Chưa chạy dotnet restore/build/test trong môi trường này.
- Chưa chạy migration và kết nối SQL Server thực tế.
- Cần tạo migration EF Core trước khi khởi chạy lần đầu.
- Quên/đổi mật khẩu qua email/token chưa hoàn thiện.
- Quản trị người dùng, khóa/mở tài khoản và CRUD danh mục chưa hoàn thiện.
- Upload ảnh, biểu đồ dashboard và phân trang UI còn thiếu.
- Integration tests HTTP và kiểm thử bảo mật thực tế còn thiếu.
- Cần rà soát quyền sở hữu khóa học của Mentor khi sửa/xóa.
- Cần kiểm tra Console/Network và responsive trên thiết bị thật.

Các mục chưa xác minh không được tính là hoàn thành.
