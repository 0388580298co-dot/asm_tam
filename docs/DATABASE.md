# DATABASE — EduFlow
## Quan hệ
- Categories 1—N Courses.
- AspNetUsers 1—N Courses qua MentorId nullable.
- AspNetUsers 1—N Enrollments qua StudentId.
- Courses 1—N Enrollments.
- Unique index (StudentId, CourseId) chặn đăng ký trùng.
## Bảng nghiệp vụ
| Bảng | Trường chính | Mục đích |
|---|---|---|
| Categories | Id, Name, Description | Danh mục khóa học |
| Courses | Id, Title, Price, DurationHours, CategoryId, MentorId, IsPublished | Nội dung khóa học |
| Enrollments | Id, StudentId, CourseId, Status, ProgressPercent | Ghi danh |
| AspNetUsers/Roles | Identity schema | Tài khoản và phân quyền |
Database được tạo lần đầu bằng EnsureCreatedAsync. Chưa có migration được commit; cần sinh InitialCreate bằng EF CLI khi chuyển sang quy trình migration có version.