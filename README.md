# Quản lý học viên tại Trung tâm Tin học Nova

Đồ án cuối kỳ môn Lập trình .NET, lớp **D19QTANM1**.

Phần mềm giúp nhân viên trung tâm quản lý học viên từ lúc ghi danh đến khi có kết quả học tập. Dự án dùng C# WinForms, .NET Framework 4.8 và ADO.NET với SQL Server.

## Phân công

| Thành viên | Mã sinh viên | Công việc |
|---|---|---|
| Nguyễn Hải Đăng | 24810320310 | Đăng nhập, đổi mật khẩu và quản lý học viên |
| Đoàn Thành Đạt | 24810320056 | Quản lý khóa học và lớp học |
| Ngô Hoàng Hải | 24810320650 | Đăng ký học, kết quả và thống kê |

[Sơ đồ phân công](docs/images/so_do_phan_cong.png) · [Hướng dẫn theo từng phần](docs/HUONG_DAN_THUC_HIEN.md)

## Cách chạy

1. Tải toàn bộ repository và mở `NovaCenter.sln` trên Windows bằng Visual Studio. Máy cần **.NET desktop development**, **.NET Framework 4.8 Developer Pack** và **SQL Server LocalDB**.
2. Chọn **NovaCenter** làm Startup Project rồi nhấn **F5**. Lần đầu, chương trình tạo CSDL `NovaCenterDB` cùng dữ liệu mẫu.
3. Đăng nhập bằng `admin` / `Admin@123` hoặc `nhanvien` / `Nova@123` trên CSDL mới. Nếu đã đổi mật khẩu thì dùng mật khẩu mới.

Nếu dùng SQL Server khác, sửa kết nối trong `NovaCenter/App.config`. Có thể chạy `Database/ScriptDB.sql` bằng SSMS để tạo CSDL. [Hướng dẫn chạy và kiểm thử](docs/CHAY_VA_KIEM_THU.md)

## Thử một lượt từ đầu đến cuối

1. Ở tab **Học viên**, bấm **Nhập mới**, thêm học viên mã `HVDEMO` rồi thử tìm theo mã.
2. Tạo khóa `DEMO` với học phí 1.000.000 đ. Mở lớp `DEMO-01` thuộc khóa đó, đặt sĩ số 2 và chọn ngày kết thúc sau hôm nay.
3. Đăng ký `HVDEMO` vào lớp. Thử đăng ký lần nữa để xem thông báo trùng.
4. Qua tab **Kết quả học tập**, chọn lớp và nhập điểm quá trình `8`, điểm cuối kỳ `9`. Điểm trung bình là `8,60`, xếp loại **Đạt**.
5. Mở tab **Thống kê** để xem lớp có một đăng ký và tổng học phí đăng ký 1.000.000 đ. Dùng nút **Xuất báo cáo CSV** để lưu tệp.

Lớp đầy, lớp có trạng thái **Kết thúc** hoặc lớp đã qua ngày kết thúc sẽ từ chối đăng ký mới và khôi phục đăng ký đã hủy. Học phí được lưu theo lúc ghi danh. Điểm trung bình tính theo 40% điểm quá trình và 60% điểm cuối kỳ. [Yêu cầu và quy tắc nghiệp vụ](docs/PHAN_TICH_YEU_CAU.md)

## Mã nguồn và CSDL

| Thư mục | Nội dung |
|---|---|
| `NovaCenter/GUI` | Form, Designer và sự kiện nút bấm |
| `NovaCenter/DTO` | Dữ liệu học viên, khóa học, lớp học và phiên đăng nhập |
| `NovaCenter/BUS` | Kiểm tra dữ liệu nhập và quyền sử dụng |
| `NovaCenter/DAL` | Truy vấn SQL có tham số và giao dịch khi đăng ký |
| `Database` | Script tạo bảng và dữ liệu mẫu |

CSDL có sáu bảng `TaiKhoan`, `HocVien`, `KhoaHoc`, `LopHoc`, `DangKy` và `KetQua`. Khóa học có nhiều lớp. Phiếu đăng ký nối học viên với lớp, và mỗi phiếu có tối đa một kết quả.

## Kiểm thử

Chạy lệnh sau từ thư mục có `NovaCenter.sln`.

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\Verify.ps1
```

Bản nộp build thành công và đạt **70/70 ca tự động** trên Windows với SQL Server LocalDB. Script dùng CSDL thử riêng và lưu kết quả trong `TestOutput`. Hộp thoại xóa và lưu tệp, mở CSV bằng Excel và chạy trên máy khác là các bước thử tay. [Nhật ký kiểm thử](docs/images/verification.txt) · [Danh sách ca thử](docs/KE_HOACH_KIEM_THU.md)

## Hình ảnh chương trình

| Màn hình | Hình minh họa |
|---|---|
| Đăng nhập | ![Đăng nhập](docs/images/01_login.png) |
| Học viên | ![Học viên](docs/images/02_students.png) |
| Khóa học | ![Khóa học](docs/images/03_courses.png) |
| Lớp học | ![Lớp học](docs/images/04_classes.png) |
| Đăng ký | ![Đăng ký](docs/images/05_enrollment.png) |
| Kết quả | ![Kết quả](docs/images/06_results.png) |
| Thống kê | ![Thống kê](docs/images/07_report.png) |
| Đổi mật khẩu | ![Đổi mật khẩu](docs/images/08_password.png) |
