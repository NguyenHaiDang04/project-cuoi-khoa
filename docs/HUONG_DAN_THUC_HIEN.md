# HƯỚNG DẪN THEO PHẦN VIỆC

## 1. Cấu trúc dùng chung

Mở NovaCenter.sln để làm việc trên cùng project. DTO chứa dữ liệu; BUS kiểm tra quy tắc; DAL truy vấn SQL; GUI nhận thao tác của người dùng.

Các tệp dùng chung gồm Program.cs, App.config, DTO/Models.cs, DAL/Db.cs, DatabaseInitializer.cs, GUI/Ui.cs, AppTheme.cs, Branding.cs, MainForm.cs, MainForm.Designer.cs, MainForm.Layout.cs và hai script Database. Khi sửa phần dùng chung cần kiểm tra lại toàn bộ chương trình.

## 2. Nguyễn Hải Đăng — Tài khoản, học viên, giao diện và phản hồi

| Phần | Tệp chính |
|---|---|
| Đăng nhập, đổi mật khẩu | GUI/LoginForm.*, GUI/MainForm.Password.cs |
| Xác thực | BUS/AuthService.cs, PasswordHasher.cs, DAL/AccountRepository.cs |
| Học viên | GUI/MainForm.Students.cs, BUS/StudentService.cs, DAL/StudentRepository.cs |
| Giao diện chung | GUI/AppTheme.cs, Branding.cs, MainForm.Layout.cs, Assets |
| Góp ý | GUI/FeedbackForm.cs, BUS/FeedbackService.cs, DAL/FeedbackRepository.cs |

Luồng lưu học viên: kiểm tra ô bắt buộc → tạo Student → gọi StudentService → lưu SQL → tải lại bảng. studentId bằng 0 là thêm mới; khác 0 là cập nhật dòng đã chọn.

Luồng phản hồi: chọn loại/chức năng → nhập tiêu đề và mô tả → tùy chọn ảnh → gửi → xem danh sách. Nhân viên chỉ xem phần của mình; quản trị viên cập nhật trạng thái xử lý.

## 3. Đoàn Thành Đạt — Khóa học và lớp học

| Phần | Tệp chính |
|---|---|
| Nút và sự kiện | GUI/MainForm.Training.cs |
| Kiểm tra nghiệp vụ | BUS/TrainingService.cs |
| Truy vấn SQL | DAL/TrainingRepository.cs |

Khóa học có mã, tên, số giờ, học phí và trạng thái. Lớp có mã, khóa học, giảng viên, ngày bắt đầu/kết thúc, sĩ số tối đa và trạng thái.

Khi lưu lớp, đọc khóa đang chọn và thông tin trên form. BUS kiểm tra ngày, sĩ số và khóa hợp lệ; DAL thêm/cập nhật. Lớp đã có đăng ký không được chuyển sang khóa khác. Không xóa khóa hoặc lớp đang được dữ liệu khác tham chiếu.

Kiểm tra: thêm khóa, thêm lớp, sửa giảng viên, nhập ngày sai, thử xóa dữ liệu đang được dùng, thử mở lớp cho khóa ngừng hoạt động.

Ảnh màn hình quản lý khóa học:

![Quản lý khóa học](images/03_courses.png)

Ảnh màn hình quản lý lớp học:

![Quản lý lớp học](images/04_classes.png)

[Chi tiết phần việc Đoàn Thành Đạt](PHAN_VIEC_DOAN_THANH_DAT.md)

## 4. Ngô Hoàng Hải — Đăng ký, kết quả và thống kê

| Phần | Tệp chính |
|---|---|
| Nút và sự kiện | GUI/MainForm.Study.cs |
| Kiểm tra nghiệp vụ | BUS/StudyService.cs |
| Truy vấn và giao dịch | DAL/StudyRepository.cs |
| Xuất tệp dùng chung | BUS/CsvExporter.cs |

Ghi danh: chọn học viên và lớp → kiểm tra trạng thái/số chỗ → ghi đăng ký và mức học phí hiện tại. Giao dịch SQL giữ việc kiểm tra số chỗ và lưu đăng ký trong cùng một lượt.

Nhập điểm: chọn lớp, chọn dòng học viên, nhập điểm 0–10 rồi lưu. SQL tính trung bình 40% quá trình + 60% cuối kỳ. Giao diện hiện Đạt nếu điểm TB từ 5.

Thống kê loại đăng ký đã hủy, giữ học phí ghi danh và tổng hợp theo lớp. Các nút được bố trí theo chiều rộng nội dung để không bị cắt khi thu nhỏ cửa sổ.

Kiểm tra: đăng ký trùng, lớp đầy, lớp kết thúc, hủy/khôi phục, nhập điểm 8 và 9, thử điểm sai, đối chiếu thống kê và mở CSV.

![Đăng ký học](images/05_enrollment.png)

![Kết quả học tập](images/06_results.png)

![Thống kê và xuất CSV](images/07_report.png)

[Chi tiết phần việc Ngô Hoàng Hải](PHAN_VIEC_NGO_HOANG_HAI.md)

## 5. Ghép và kiểm tra

Các gói phần việc là mã nguồn ghép vào repo gốc, không phải ba ứng dụng độc lập. Giữ đúng đường dẫn; không chép bin, obj hoặc .git từ máy khác. Trước khi chép, cập nhật repo và lưu phần đang làm của mình.

Sau khi ghép, Build Solution và chạy Verify.ps1 -Configuration Release. Kiểm tra git diff để biết chính xác những gì thay đổi. Tệp đã giống phiên bản trên repo sẽ không tạo thay đổi mới trong Git. Mỗi thành viên tự kiểm tra, giải thích và commit phần thực sự chỉnh sửa.
