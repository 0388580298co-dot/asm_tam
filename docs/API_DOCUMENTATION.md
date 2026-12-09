# API Documentation
Base URL: `/api`; JSON UTF-8.
| Method | Endpoint | Mô tả |
|---|---|---|
| GET | /courses | Danh sách khóa học đã xuất bản; query q, category, page, pageSize (1–50) |
| GET | /courses/{id} | Chi tiết khóa học đã xuất bản |
Ví dụ: `GET /api/courses?q=javascript&page=1&pageSize=10`.
Danh sách trả total, page, pageSize, items. Mã trạng thái: 200 thành công, 404 không tìm thấy. API hiện chỉ có endpoint đọc; chưa triển khai API JWT.