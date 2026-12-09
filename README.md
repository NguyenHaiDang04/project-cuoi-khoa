# QUẢN LÝ HỌC VIÊN TẠI TRUNG TÂM TIN HỌC NOVA

Đồ án cuối kỳ môn **Lập trình .NET** — lớp **D19QTANM1**.

## 1. Giới thiệu

Phần mềm hỗ trợ nhân viên quản lý học viên, khóa học, lớp học, đăng ký học và kết quả học tập. Chương trình sử dụng C# WinForms, .NET Framework 4.8, ADO.NET và SQL Server.

Giao diện gồm menu bên trái, bảng danh sách và vùng nhập thông tin. Các trang dùng cùng màu sắc và cách bố trí. Ngoài nghiệp vụ đào tạo, người dùng có thể gửi góp ý hoặc báo lỗi, đính kèm ảnh và theo dõi trạng thái xử lý.

## 2. Thành viên và phân công

| Thành viên | Mã sinh viên | Phần việc |
|---|---|---|
| Nguyễn Hải Đăng | 24810320310 | Tài khoản, học viên, giao diện chung và góp ý/báo lỗi |
| [Đoàn Thành Đạt](docs/PHAN_VIEC_DOAN_THANH_DAT.md) | 24810320056 | Khóa học, lớp học và các điều kiện mở lớp |
| [Ngô Hoàng Hải](docs/PHAN_VIEC_NGO_HOANG_HAI.md) | 24810320650 | Đăng ký học, kết quả học tập, thống kê và xuất báo cáo |

[Hướng dẫn theo phần việc](docs/HUONG_DAN_THUC_HIEN.md)

## 3. Chuẩn bị và chạy chương trình

1. Cài Visual Studio 2022 với **.NET desktop development**, .NET Framework 4.8 Developer Pack và SQL Server Express LocalDB.
2. Tải toàn bộ repo, giải nén và mở **NovaCenter.sln**.
3. Chọn project **NovaCenter** làm Startup Project, nhấn **F5**.
4. Chờ kết nối CSDL, sau đó đăng nhập.

| Quyền | Tài khoản mẫu | Mật khẩu mẫu |
|---|---|---|
| Quản trị viên | admin | Admin@123 |
| Nhân viên | nhanvien | Nova@123 |

Tài khoản mẫu áp dụng với CSDL mới. Nếu đã đổi mật khẩu thì dùng mật khẩu mới. Chương trình sử dụng tài khoản được cấp sẵn; mục Đăng ký học là ghi danh vào lớp, không phải đăng ký tài khoản.

Lần đầu chạy, chương trình tạo NovaCenterDB và dữ liệu mẫu. Khi cập nhật từ phiên bản cũ, chương trình bổ sung bảng còn thiếu và giữ dữ liệu hiện có. Nếu dùng SQL Server khác, sửa kết nối trong NovaCenter/App.config; có thể tạo CSDL bằng Database/ScriptDB.sql.

[Hướng dẫn cài đặt và kiểm thử](docs/CHAY_VA_KIEM_THU.md)

## 4. Một lượt sử dụng

1. Thêm học viên HVDEMO, nhập thông tin và bấm Lưu thay đổi.
2. Tạo khóa DEMO, 30 giờ, học phí 1.000.000 đồng.
3. Mở lớp DEMO-01 thuộc khóa DEMO, chọn ngày hợp lệ và sĩ số tối đa 2.
4. Đăng ký HVDEMO vào DEMO-01; thử đăng ký lại để kiểm tra chặn trùng.
5. Nhập điểm quá trình 8, điểm cuối kỳ 9. Điểm trung bình là 8,60, xếp loại Đạt.
6. Xem Thống kê, xuất báo cáo CSV và mở tệp bằng Excel.
7. Gửi một góp ý; đăng nhập quản trị viên để xem và cập nhật trạng thái xử lý.

## 5. Cấu trúc chương trình

| Thư mục | Nội dung |
|---|---|
| NovaCenter/GUI | Form, bố cục và sự kiện nút bấm |
| NovaCenter/DTO | Đối tượng dữ liệu và phiên đăng nhập |
| NovaCenter/BUS | Kiểm tra dữ liệu, quyền và quy tắc nghiệp vụ |
| NovaCenter/DAL | Kết nối và câu lệnh SQL có tham số |
| Database | Script tạo CSDL, bảng và dữ liệu mẫu |
| NovaCenter/Tests | Bộ kiểm thử tự động trên CSDL riêng |
| docs | Phân tích, hướng dẫn và ảnh chương trình |

Luồng xử lý: **Giao diện → BUS → DAL → SQL Server**. CSDL gồm TaiKhoan, HocVien, KhoaHoc, LopHoc, DangKy, KetQua và GopY.

## 6. Kiểm thử

Chạy tại thư mục có NovaCenter.sln:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\Verify.ps1 -Configuration Release
```

Bản Release build thành công và đạt **113/113 kiểm tra tự động**. Nội dung gồm đăng nhập, CRUD, phân quyền, điều kiện đăng ký, điểm, CSV, góp ý và bố cục nút trên 7 trang ở kích thước 1120×720, 1366×768, 1600×900. CSDL thử Nova_Test_ được tạo riêng và dọn sau khi chạy.

Hộp thoại chọn/lưu tệp, thao tác xóa có xác nhận, mở CSV bằng Excel và hiển thị DPI trên máy khác cần kiểm tra trực tiếp.

[Nhật ký kiểm thử](docs/images/verification.txt) · [Kế hoạch kiểm thử](docs/KE_HOACH_KIEM_THU.md)

## 7. Hình ảnh

![Quản lý học viên](docs/images/02_students.png)

### Khóa học — phần việc Đoàn Thành Đạt

Danh sách khóa học, thời lượng, học phí và các nút thêm, lưu, xóa.

![Quản lý khóa học](docs/images/03_courses.png)

### Lớp học — phần việc Đoàn Thành Đạt

Danh sách lớp theo khóa học; nhập giảng viên, ngày học, sĩ số và trạng thái.

![Quản lý lớp học](docs/images/04_classes.png)

[Chi tiết phần khóa học và lớp học](docs/PHAN_VIEC_DOAN_THANH_DAT.md)

### Đăng ký học — phần việc Ngô Hoàng Hải

Ghi danh học viên vào lớp, theo dõi học phí lúc đăng ký và trạng thái học.

![Đăng ký học](docs/images/05_enrollment.png)

### Kết quả học tập — phần việc Ngô Hoàng Hải

Lưu điểm quá trình, điểm cuối kỳ, tính trung bình và xếp loại.

![Kết quả học tập](docs/images/06_results.png)

### Thống kê và xuất CSV — phần việc Ngô Hoàng Hải

![Thống kê](docs/images/07_report.png)

[Chi tiết phần đăng ký, kết quả và thống kê](docs/PHAN_VIEC_NGO_HOANG_HAI.md)

### Góp ý và báo lỗi

![Góp ý và báo lỗi](docs/images/09_feedback.png)

[Phân tích yêu cầu](docs/PHAN_TICH_YEU_CAU.md) · [Giải thích giao diện](docs/GIAO_DIEN_DON_GIAN.md)
