FUNewsManagement — Razor Pages & SignalR

Tài liệu này hướng dẫn cấu hình, chạy project, tài khoản test, và kiểm thử các tính năng realtime trong FU News Management System nâng cấp từ MVC sang Razor Pages + SignalR.

---

Yêu cầu hệ thống

- .NET SDK 8.0 (hoặc tương thích với project net8.0)
- SQL Server 2012 trở lên (local hoặc remote)
- PowerShell (Windows)
- Trình duyệt hiện đại (Chrome, Edge, Firefox)

---

Cấu hình kết nối

1. Mở file FUNewsManagement/appsettings.json.
2. Cập nhật chuỗi kết nối đến SQL Server của bạn:

"ConnectionStrings": {
  "DefaultConnection": "server=localhost;uid=sa;pwd=YourStrong!Pass;database=FUNewsManagement;TrustServerCertificate=true"
}

3. Thay đổi thông tin admin mặc định nếu cần (AdminAccount trong appsettings.json).

---

Tạo database & chạy migrations

- Project dùng Entity Framework Core.
- Tạo database bằng lệnh EF Core (nếu migrations đã có sẵn):

cd D:\FPT\.Net\FUNewsManagement\DataAccessLayer
dotnet ef database update --project ..\DataAccessLayer\DataAccessLayer.csproj --startup-project ..\FUNewsManagement\FUNewsManagement.csproj

> Nếu không có migration, tạo mới bằng:
dotnet ef migrations add Initial
dotnet ef database update

---

Chạy ứng dụng

Từ thư mục gốc workspace (FUNewsManagement.sln):

cd D:\FPT\.Net\FUNewsManagement
dotnet build FUNewsManagement.sln
dotnet run --project FUNewsManagement\FUNewsManagement.csproj

Mở trình duyệt tới: https://localhost:5001

---

Tài khoản test

Admin (cấu hình trong appsettings.json):
- Email: admin@FUNewsManagementSystem.org
- Password: @@abc123@@

Staff / Lecturer (thêm thủ công vào bảng SystemAccount):
- Staff:
  - Email: staff@example.org
  - Password: Staff123!
  - Role: Staff
- Lecturer:
  - Email: lecturer@example.org
  - Password: Lecturer123!
  - Role: Lecturer

> Có thể sử dụng script SQL mẫu để thêm 3 tài khoản này vào database.

---

Các tính năng chính (Razor Pages + SignalR)

1. Quản lý tài khoản (Admin)
- CRUD tài khoản qua Razor Pages modal (AJAX).
- SignalR thông báo:
  - Khi Admin thêm tài khoản → thông báo cho tất cả Staff.
  - Khi xóa/khóa tài khoản → tất cả session của tài khoản đó bị logout.

2. Quản lý danh mục (Staff)
- CRUD danh mục qua Razor Pages.
- SignalR tự động cập nhật dropdown cho các user khác.
- Hỗ trợ drag-and-drop ordering real-time.

3. Quản lý bài viết (Staff)
- CRUD bài viết & tag.
- SignalR thông báo realtime:
  - New Article → tất cả user nhận “📰 New Article Published by [Author]”.
  - Admin dashboard cập nhật tự động.
  - Edit → update realtime cho các viewer khác.
  - Delete → toast warning hiển thị.

4. Comment & Discussion (Staff / Lecturer)
- Realtime comment panel cho mỗi bài viết.
- Hỗ trợ: emoji, @mention, markdown nhẹ.
- Admin có thể xóa comment → author nhận thông báo realtime.

5. Notification Hub (SignalR)
- Hub trung tâm: NotificationHub.cs
- Nhóm theo role:
  - Group_Admin → tất cả sự kiện hệ thống
  - Group_Staff → Category & Article updates
  - Group_Lecturer → New article & comment updates
- Login → tự động join group
- Logout → rời group

6. Dashboard realtime (Admin)
- Hiển thị tổng số: Articles, Accounts, Categories, Comments (Chart.js).
- CRUD events → update realtime dashboard.
- Cho phép đổi loại biểu đồ (Bar, Pie, Line).

7. Tag Management
- CRUD tags qua Razor Pages.
- SignalR:
  - Add → cập nhật form tạo bài viết.
  - Delete → toast: “Tag XYZ was deleted by Admin.”

8. Báo cáo & lọc dữ liệu (Admin)
- Lọc theo khoảng CreatedDate.
- Nhóm theo category hoặc author.
- Tổng số bài Active vs Inactive.
- Sort theo CreatedDate desc.
- (Tuỳ chọn) Export Excel (EPPlus / ClosedXML).

9. Audit & Live Change Monitor
- Staff đang edit → Admin xem realtime ai đang chỉnh sửa bài viết.
- Ví dụ: “Nguyen Van A is editing article #123 (at 10:35:21).”

---

Kiểm thử nhanh

1. Login Admin → CRUD Account → xem SignalR notify.
2. Login Staff → CRUD Category → check realtime dropdown update.
3. Staff tạo bài viết → các user khác nhận thông báo realtime.
4. Comment bài viết → realtime hiển thị cho tất cả user.
5. Delete bài viết / tag → toast message và update liên kết.

---

Thực hành nhanh PowerShell

- Build & Run:

cd D:\FPT\.Net\FUNewsManagement
dotnet build FUNewsManagement.sln
dotnet run --project FUNewsManagement\FUNewsManagement.csproj

- Migration (nếu cần):

cd D:\FPT\.Net\FUNewsManagement\DataAccessLayer
dotnet ef database update --project DataAccessLayer.csproj --startup-project ..\FUNewsManagement\FUNewsManagement.csproj

---

