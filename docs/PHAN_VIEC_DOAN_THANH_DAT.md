# PHẦN VIỆC ĐOÀN THÀNH ĐẠT

**Sinh viên:** Đoàn Thành Đạt — **Mã sinh viên:** 24810320056 — **Lớp:** D19QTANM1.

**Đề tài:** Quản lý học viên tại Trung tâm Tin học Nova.

## 1. Phạm vi

Quản lý khóa học và lớp học. Hai bảng chính là `KhoaHoc` và `LopHoc`; mỗi lớp thuộc một khóa học.

## 2. Quản lý khóa học

Màn hình hiển thị mã khóa, tên khóa, thời lượng, học phí và trạng thái hoạt động.

- Bấm **+ Thêm khóa học** để nhập thông tin mới.
- Chọn một dòng để xem và chỉnh sửa thông tin, sau đó bấm **Lưu khóa học**.
- Quản trị viên được xóa khóa hợp lệ; khóa đang có lớp liên quan được CSDL bảo vệ.
- Số giờ từ 1 đến 2000, học phí từ 0 đến 999.999.999 đồng; mã khóa không trùng.

![Màn hình quản lý khóa học](images/03_courses.png)

## 3. Quản lý lớp học

Màn hình hiển thị mã lớp, khóa học, giảng viên, ngày bắt đầu/kết thúc, sĩ số tối đa, số đã đăng ký và trạng thái.

- Bấm **+ Mở lớp học**, chọn khóa và nhập các thông tin cần thiết.
- Chọn dòng lớp có sẵn để sửa, sau đó bấm **Lưu lớp học**.
- Ngày kết thúc không trước ngày bắt đầu; sĩ số tối đa từ 1 đến 1000.
- Không mở lớp mới cho khóa ngừng hoạt động.
- Lớp đã có đăng ký không được chuyển sang khóa khác.
- Quản trị viên chỉ xóa lớp khi không có dữ liệu liên quan.

![Màn hình quản lý lớp học](images/04_classes.png)

Các ảnh trên được chụp trong lượt kiểm thử giao diện mới. Dữ liệu hiển thị là dữ liệu thử, không phải số liệu vận hành của trung tâm.

## 4. Các tệp xử lý

| Tệp | Nội dung |
|---|---|
| [MainForm.Training.cs](../NovaCenter/GUI/MainForm.Training.cs) | Nhận thao tác chọn, thêm, lưu và xóa khóa/lớp |
| [TrainingService.cs](../NovaCenter/BUS/TrainingService.cs) | Kiểm tra quyền, dữ liệu nhập và điều kiện nghiệp vụ |
| [TrainingRepository.cs](../NovaCenter/DAL/TrainingRepository.cs) | Đọc và ghi hai bảng bằng SQL có tham số |
| [MainForm.Layout.cs](../NovaCenter/GUI/MainForm.Layout.cs) | Bố cục hai trang trong hàm ConfigureTrainingPages |
| [Schema.sql](../Database/Schema.sql) | Cấu trúc bảng, khóa ngoại và dữ liệu mẫu |

Luồng lưu: **bấm nút → lấy thông tin trên form → BUS kiểm tra → DAL lưu SQL → tải lại bảng → thông báo**.

## 5. Nội dung kiểm tra

Thêm và sửa khóa/lớp; nhập sai ngày; chọn khóa ngừng hoạt động; sửa lớp đã có đăng ký; xóa bản ghi có liên kết; kiểm tra nút và bảng khi thu nhỏ cửa sổ.

Bản tích hợp đạt **113/113 kiểm tra tự động**. Nhật ký chi tiết tại [verification.txt](images/verification.txt). Hộp thoại xác nhận xóa và hiển thị trên máy trình bày cần kiểm tra trực tiếp.

[Quay về hướng dẫn nhóm](HUONG_DAN_THUC_HIEN.md) · [Quay về README](../README.md)
