# PHẦN VIỆC NGUYỄN HẢI ĐĂNG

**Sinh viên:** Nguyễn Hải Đăng — **MSV:** 24810320310 — **Lớp:** D19QTANM1

**Đề tài:** Xây dựng phần mềm quản lý học viên tại Trung tâm Tin học Nova

**Nhánh làm việc:** `hoc-vien` — **Bảng phụ trách:** `TaiKhoan`, `HocVien`.

## 1. Chức năng và file chính

Phần chương trình này đã có mã nguồn trong bản chung. Lần cập nhật này bổ sung 15 ca kiểm tra và tài liệu bàn giao để đối chiếu chức năng đang có.

| Chức năng | File giao diện | File xử lý và truy vấn |
|---|---|---|
| Đăng nhập, hiện/ẩn mật khẩu, Enter/Esc | [LoginForm.cs](../NovaCenter/GUI/LoginForm.cs), [LoginForm.Designer.cs](../NovaCenter/GUI/LoginForm.Designer.cs) | [AuthService.cs](../NovaCenter/BUS/AuthService.cs), [AccountRepository.cs](../NovaCenter/DAL/AccountRepository.cs) |
| Thêm, sửa, xóa và tìm học viên | [MainForm.Students.cs](../NovaCenter/GUI/MainForm.Students.cs) | [StudentService.cs](../NovaCenter/BUS/StudentService.cs), [StudentRepository.cs](../NovaCenter/DAL/StudentRepository.cs) |
| Đổi mật khẩu của tài khoản đang đăng nhập | [MainForm.Password.cs](../NovaCenter/GUI/MainForm.Password.cs) | AuthService, AccountRepository, [PasswordHasher.cs](../NovaCenter/BUS/PasswordHasher.cs) |

Bố cục màn hình chính nằm trong `MainForm.Designer.cs`. `Program.cs` là điểm chạy ứng dụng. Các file `MainForm.*.cs` là các phần của cùng một form, được chia theo chức năng để dễ đọc.

## 2. Cách giải thích luồng lưu học viên

1. Bấm **Nhập mới** để đưa `studentId` về 0 và xóa các ô nhập. Muốn sửa thì chọn dòng có sẵn trong bảng.
2. Bấm **Lưu học viên**. `SaveStudentClick` dùng ErrorProvider kiểm tra mã, họ tên và điện thoại bắt buộc.
3. Giao diện gom dữ liệu thành đối tượng `Student`, gọi `StudentService.SaveStudent`.
4. BUS kiểm tra quyền, chuẩn hóa mã/họ tên, kiểm tra ngày sinh, giới tính, số điện thoại và email.
5. DAL dùng câu SQL có tham số. Id bằng 0 thì INSERT, còn lại UPDATE theo Id. Ràng buộc duy nhất của CSDL chặn mã trùng.
6. Lưu thành công thì nạp lại bảng và hiện thông báo. Khi lỗi, giao diện báo lỗi và không báo lưu thành công.

Khi xóa, chỉ quản trị viên được phép xóa. Học viên đã có đăng ký được khóa ngoại bảo vệ. Đăng phụ trách học viên; các thao tác đăng ký và nhập điểm phối hợp với Hải.

## 3. Kiểm tra bổ sung đã chạy

Mã kiểm tra nằm tại [DangVerification.cs](../NovaCenter/Tests/DangVerification.cs), được gọi cùng bộ kiểm tra chung. Mỗi dòng sau tương ứng một ca PASS trong nhật ký, có tiền tố `Dang:`.

| STT | Tình huống đã kiểm tra | Kết quả |
|---|---|---|
| 1 | Lưu khi trống mã, họ tên và điện thoại | ErrorProvider hiện ở cả ba ô, không thêm bản ghi |
| 2 | Thêm lại mã HV001 | Báo trùng, số học viên không tăng |
| 3 | Điện thoại `abc` | Báo lỗi, không lưu |
| 4 | Email `email-sai` | Báo lỗi, không lưu |
| 5 | Gọi BUS với ngày sinh hôm nay | Bị từ chối |
| 6 | Gọi BUS với ngày sinh 31/12/1899 | Bị từ chối |
| 7 | Kiểm tra MaxDate của ô ngày sinh | Giới hạn tới hôm qua |
| 8 | Chọn học viên cũ, bấm Nhập mới rồi lưu HV-DANG | Thêm bản ghi mới, giữ học viên cũ |
| 9 | Nhập mã/họ tên có khoảng trắng, email để trống | Mã thành HV-DANG, họ tên được cắt khoảng trắng, email trống được chấp nhận |
| 10 | Tìm mã HV-DANG | Có đúng một dòng |
| 11 | Tìm điện thoại 0901234567 trong bộ dữ liệu thử | Có đúng một dòng |
| 12 | Tìm mã không tồn tại | Bảng rỗng, không lỗi |
| 13 | Xóa học viên tạm của ca kiểm tra | Tổng số học viên trở về trước khi thêm |
| 14 | Đổi mật khẩu với mật khẩu hiện tại sai | Báo lỗi |
| 15 | Đổi sang mật khẩu mới chỉ có ba ký tự | Báo lỗi độ dài |

Toàn bộ bộ kiểm tra đạt **60/60 PASS** trên Windows, .NET Framework 4.8 và SQL Server LocalDB. Bao gồm các ca chung về đăng nhập, thêm/sửa/xóa, phân quyền và đổi mật khẩu đúng. [Nhật ký thực tế](images/verification.txt).

## 4. Cách chạy và thực hành lại

1. Mở `NovaCenter.sln` bằng Visual Studio, nhấn F5. Máy cần .NET Framework 4.8 Developer Pack và SQL Server LocalDB theo README.
2. Với CSDL mới, đăng nhập `admin` / `Admin@123`. Nếu đã đổi mật khẩu thì dùng mật khẩu đã đổi.
3. Vào tab Học viên, bấm Nhập mới. Dùng mã chưa có, ví dụ HVDEMO, họ tên Nguyễn Minh Anh, ngày sinh 15/05/2004, điện thoại 0901234567.
4. Lưu, tìm mã vừa tạo, chọn dòng để sửa địa chỉ rồi kiểm tra lại.
5. Thử thêm trùng mã, điện thoại sai và email sai. Đối chiếu thông báo trước khi sửa lại dữ liệu hợp lệ.
6. Để chạy kiểm tra tự động, mở PowerShell tại thư mục chứa solution và chạy `./Verify.ps1`.

Script dùng CSDL `Nova_Test_...` riêng, dọn CSDL thử sau khi chạy và lưu log/ảnh trong `TestOutput`. Dữ liệu thử tự động không được ghi vào `NovaCenterDB`.

## 5. Việc còn cần thử trực tiếp trước khi bàn giao

- Bấm phím Enter/Esc thật tại màn hình đăng nhập; hiện đã kiểm tra thuộc tính gán nút.
- Bỏ trống riêng từng ô, thử nhập ngày sinh tương lai bằng bàn phím.
- Xóa học viên và thử cả **Yes** lẫn **No** trong hộp thoại xác nhận. Bộ tự động đang kiểm tra xóa qua BUS và khóa ngoại.
- Chọn đường dẫn xuất CSV, hủy hộp thoại lưu và mở CSV bằng Excel.
- Đổi mật khẩu trên CSDL demo rồi đóng/mở ứng dụng, đăng nhập bằng mật khẩu mới.
- Nhờ một bạn khác chạy trên máy thứ hai, ghi kết quả vào [kế hoạch kiểm thử](KE_HOACH_KIEM_THU.md).

Các mục này chưa có kết quả thử tay trong phiên cập nhật. Khi thuyết trình, Đăng thực hành đăng nhập → thêm học viên → tìm/sửa → báo lỗi trùng mã, sau đó giải thích luồng GUI → BUS → DAL ở mục 2.
