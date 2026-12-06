# HƯỚNG DẪN CHẠY VÀ KIỂM THỬ

## 1. Yêu cầu máy

- Windows và Visual Studio 2022, workload .NET desktop development.
- .NET Framework 4.8 Developer Pack.
- SQL Server Express LocalDB, instance (localdb)\MSSQLLocalDB.

SSMS là công cụ quản lý CSDL; cài SSMS không thay thế việc cài SQL Server/LocalDB.

## 2. Mở đúng project

Tải toàn bộ repository, không tải riêng thư mục chứa các file .cs. Mở NovaCenter.sln ở thư mục gốc. Project cần các thư mục Database, NovaCenter và tệp App.config.

Trong Visual Studio, chọn NovaCenter làm Startup Project, Build Solution rồi F5. Nếu cần, chuyển cấu hình sang Release. Đóng phiên app cũ trước khi build lại cùng cấu hình để tránh file exe đang bị sử dụng.

Với CSDL mới, đăng nhập admin/Admin@123 hoặc nhanvien/Nova@123. Tài khoản đã đổi mật khẩu dùng mật khẩu mới.

## 3. CSDL

Chương trình tự tạo NovaCenterDB và dữ liệu mẫu khi LocalDB hoạt động. Khi nâng cấp, script chỉ bổ sung bảng chưa có, không xóa dữ liệu cũ.

Nếu dùng SQL Server khác, sửa chuỗi kết nối trong NovaCenter/App.config. Có thể chạy Database/ScriptDB.sql trong SSMS trước khi mở chương trình. Tài khoản mẫu được khởi tạo bằng chương trình để mật khẩu được băm trước khi lưu.

## 4. Kiểm thử tự động

Mở PowerShell tại thư mục có NovaCenter.sln:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\Verify.ps1 -Configuration Release
```

Kết quả bản hiện tại:

```text
RESULT: PASS (113 checks)
```

Kết quả, ảnh màn hình và CSV nằm trong TestOutput. Script dùng CSDL Nova_Test_ riêng; không chạy các ca thay đổi dữ liệu trên NovaCenterDB thường dùng.

## 5. Kiểm tra trực tiếp

| Thao tác | Kết quả cần thấy |
|---|---|
| Đăng nhập sai | Báo lỗi, vẫn ở màn hình đăng nhập |
| Thêm HVDEMO, sửa điện thoại, tìm lại | Dữ liệu được lưu và tra cứu đúng |
| Thêm lại cùng mã | Bị chặn trùng |
| Tạo khóa và lớp | Chọn được khóa, ngày và sĩ số hợp lệ |
| Đăng ký vào lớp đầy/kết thúc | Bị từ chối |
| Nhập điểm 8 và 9 | Điểm TB 8,60, Đạt |
| Xuất CSV, mở bằng Excel | Đọc được tiếng Việt và số liệu |
| Gửi góp ý kèm ảnh | Có trong danh sách, quản trị viên đọc được |
| Thu nhỏ từng trang | Nút không bị cắt, bảng có thanh cuộn khi cần |

## 6. Lỗi thường gặp

- Thiếu framework: cài .NET Framework 4.8 Developer Pack.
- Không kết nối CSDL: kiểm tra LocalDB và App.config, sau đó bấm Kết nối lại.
- Không ghi đè được exe: đóng app đang chạy, hoặc build cấu hình Release riêng.
- Bị từ chối xóa: kiểm tra quyền quản trị viên và dữ liệu đang được bảng khác tham chiếu.
