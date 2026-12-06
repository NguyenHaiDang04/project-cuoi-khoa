# PHẦN VIỆC NGUYỄN HẢI ĐĂNG

**Mã sinh viên:** 24810320310 — **Lớp:** D19QTANM1.

## 1. Phạm vi

Tài khoản, hồ sơ học viên, giao diện chung và góp ý/báo lỗi. Bảng nghiệp vụ: TaiKhoan, HocVien, GopY.

## 2. Chức năng

- Đăng nhập bằng tài khoản được cấp, hiện/ẩn mật khẩu và đổi mật khẩu.
- Thêm, sửa, tìm học viên; quản trị viên xóa bản ghi hợp lệ.
- Bố trí menu, bảng, ô nhập, màu và logo dùng chung.
- Gửi phản hồi kèm ảnh; nhân viên theo dõi phần đã gửi; quản trị viên xem và cập nhật trạng thái.

## 3. Luồng cần giải thích

1. Nhấn Thêm học viên: xóa ô nhập và đặt studentId về 0.
2. Nhấn Lưu thay đổi: kiểm tra mã, họ tên, điện thoại rồi tạo Student.
3. StudentService chuẩn hóa và kiểm tra dữ liệu.
4. StudentRepository dùng SQL có tham số; Id 0 thì INSERT, còn lại UPDATE.
5. Lưu thành công mới tải lại danh sách và báo kết quả.

Mật khẩu không lưu dạng rõ; PasswordHasher tạo giá trị băm có salt. BUS kiểm tra quyền độc lập với việc bật/tắt nút trên giao diện.

## 4. Tệp cần đọc

LoginForm.*, MainForm.Students.cs, MainForm.Password.cs, AuthService.cs, StudentService.cs, AccountRepository.cs, StudentRepository.cs; phần phản hồi gồm FeedbackForm.cs, FeedbackService.cs, FeedbackRepository.cs. Màu và bố cục nằm trong AppTheme.cs và MainForm.Layout.cs.

## 5. Kiểm tra

Thử đăng nhập đúng/sai, trường trống, mã trùng, điện thoại/email sai, tìm theo mã/tên/điện thoại, đổi mật khẩu và quyền xóa của nhân viên. Thử gửi phản hồi có/không có ảnh, ảnh lỗi/quá dung lượng và quyền xem theo tài khoản.
