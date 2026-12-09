# TEST CASES
Trạng thái mặc định Not Run; cần chạy và cập nhật sau kiểm thử.
| ID | Chức năng | Dữ liệu đầu vào | Các bước thực hiện | Kết quả mong đợi | Trạng thái |
|---|---|---|---|---|---|
| TC001 | Đăng ký | Email hợp lệ, mật khẩu mạnh | Mở form, nhập và gửi | Tạo Student thành công | Not Run |
| TC002 | Đăng ký | Email trùng | Đăng ký lại email cũ | Báo lỗi, không tạo trùng | Not Run |
| TC003 | Đăng ký | Email sai | Nhập email không hợp lệ | Validation từ chối | Not Run |
| TC004 | Đăng ký | Mật khẩu yếu | Nhập mật khẩu yếu | Identity từ chối | Not Run |
| TC005 | Đăng nhập | Thông tin đúng | Đăng nhập tài khoản hoạt động | Tạo phiên đăng nhập | Not Run |
| TC006 | Đăng nhập | Sai mật khẩu | Nhập sai mật khẩu | Không đăng nhập | Not Run |
| TC007 | Đăng nhập | Tài khoản inactive | Đăng nhập tài khoản khóa | Từ chối truy cập | Not Run |
| TC008 | Đăng xuất | Phiên hợp lệ | Nhấn đăng xuất | Kết thúc phiên | Not Run |
| TC009 | Phân quyền | Student mở Create | Mở /Courses/Create | Từ chối quyền | Not Run |
| TC010 | Phân quyền | Anonymous mở trang bảo vệ | Truy cập URL cần đăng nhập | Chuyển đến Login | Not Run |
| TC011 | Danh sách | Không bộ lọc | Mở /Courses | Chỉ hiện khóa published | Not Run |
| TC012 | Tìm kiếm | q=JavaScript | Tìm kiếm | Trả kết quả khớp | Not Run |
| TC013 | Tìm kiếm | q không tồn tại | Tìm kiếm | Hiện empty state | Not Run |
| TC014 | Lọc danh mục | Category hợp lệ | Chọn danh mục | Chỉ hiện đúng danh mục | Not Run |
| TC015 | Phân trang | page=0 | Mở page=0 | Chuẩn hóa page 1 | Not Run |
| TC016 | API | pageSize=1000 | GET /api/courses | Giới hạn 50 | Not Run |
| TC017 | API | Id hợp lệ | GET /api/courses/{id} | Trả JSON 200 | Not Run |
| TC018 | API | Id lạ | GET /api/courses/999999 | Trả 404 | Not Run |
| TC019 | Tạo khóa | Dữ liệu đúng | Mentor tạo khóa học | Lưu thành công | Not Run |
| TC020 | Tạo khóa | Thiếu tiêu đề | Gửi form trống | Validation báo lỗi | Not Run |
| TC021 | Tạo khóa | Giá âm | Nhập price âm | Validation từ chối | Not Run |
| TC022 | Tạo khóa | Thời lượng 0 | Nhập duration 0 | Validation từ chối | Not Run |
| TC023 | Sửa khóa | Id hợp lệ | Sửa tiêu đề | Dữ liệu cập nhật | Not Run |
| TC024 | Sửa khóa | Id không tồn tại | Sửa id lạ | Trả 404 | Not Run |
| TC025 | Xóa khóa | Chưa có ghi danh | Admin xóa khóa | Xóa thành công | Not Run |
| TC026 | Xóa khóa | Đã có ghi danh | Admin xóa khóa đã đăng ký | Không xóa, báo lý do | Not Run |
| TC027 | Ghi danh | Student và khóa published | Đăng ký khóa học | Tạo Enrollment Active | Not Run |
| TC028 | Ghi danh | Đăng ký lặp | Đăng ký cùng khóa lần hai | Từ chối trùng | Not Run |
| TC029 | Ghi danh | Khóa unpublished | Đăng ký khóa ẩn | Không tạo ghi danh | Not Run |
| TC030 | Ghi danh | Student id không hợp lệ | Gọi service id lạ | Từ chối | Not Run |
| TC031 | CSRF | POST không token | Gửi form thiếu token | Request bị từ chối | Not Run |
| TC032 | Bảo mật | Mật khẩu lưu trữ | Kiểm tra PasswordHash | Không lưu plaintext | Not Run |
| TC033 | Bảo mật | Cookie | Kiểm tra HTTPS cookie | HttpOnly và Secure | Not Run |
| TC034 | Vai trò | Đăng ký mới | Tạo user từ form | Chỉ được gán Student | Not Run |
| TC035 | Vai trò | Gửi role=Admin | Thêm field role từ client | Không nâng quyền | Not Run |
| TC036 | Seed | Database mới | Chạy lần đầu | Có 5 danh mục, 40 khóa | Not Run |
| TC037 | Seed | Restart | Chạy lần hai | Không nhân đôi seed | Not Run |
| TC038 | UI | Viewport 375px | Mở trang chủ mobile | Không tràn ngang | Not Run |
| TC039 | UI | Kết quả rỗng | Tìm từ khóa lạ | Hiện empty state | Not Run |
| TC040 | API | pageSize âm | GET pageSize=-5 | Chuẩn hóa tối thiểu 1 | Not Run |
| TC041 | API | Category lạ | Lọc category không tồn tại | Danh sách rỗng | Not Run |
| TC042 | Database | Giá thập phân | Lưu 150000.50 | Giữ precision 2 | Not Run |
| TC043 | Toàn vẹn | Ghi danh đồng thời | Gửi hai request cùng lúc | Unique index chặn trùng | Not Run |
| TC044 | Hiệu năng | 40+ khóa | Mở danh sách | Phân trang, không tải toàn bộ | Not Run |
| TC045 | Profile | Cập nhật tên | Đổi FullName | Lưu hồ sơ thành công | Not Run |
