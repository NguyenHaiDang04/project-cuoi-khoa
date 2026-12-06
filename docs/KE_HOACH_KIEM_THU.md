# KẾ HOẠCH VÀ KẾT QUẢ KIỂM THỬ

## 1. Môi trường

Windows, .NET Framework 4.8, SQL Server Express LocalDB. Chạy Verify.ps1 -Configuration Release trên CSDL Nova_Test_ riêng. Không sử dụng CSDL thường dùng để chạy ca thêm/sửa/xóa.

## 2. Nội dung

| Nhóm | Tình huống |
|---|---|
| Khởi tạo | Chạy hai lần, không nhân đôi dữ liệu; giữ dữ liệu mới |
| Tài khoản | Trống, sai mật khẩu, khóa tài khoản, đổi mật khẩu và giữ mật khẩu mới |
| Học viên | CRUD, mã trùng, ngày sinh, điện thoại/email, tìm kiếm và quyền xóa |
| Khóa/lớp | CRUD, ngày sai, khóa ngừng hoạt động, khóa ngoại và đổi khóa lớp |
| Đăng ký | Trùng, đầy, kết thúc, quá ngày; hủy/khôi phục; cạnh tranh chỗ cuối |
| Kết quả | Điểm 0/10, điểm ngoài khoảng, trung bình 40/60 và xếp loại |
| Báo cáo | Loại đăng ký hủy, giữ học phí lịch sử, CSV tiếng Việt và ký tự đặc biệt |
| Góp ý | Trống, loại sai, ảnh hỏng/quá 5 MB; lưu ảnh, quyền xem và trạng thái |
| Giao diện | Nút không bị cắt trên 7 trang ở ba kích thước; chữ nút có đủ chỗ |

## 3. Kết quả tự động

**113/113 kiểm tra đạt.** Nhật ký: [verification.txt](images/verification.txt). Ảnh chụp trong quá trình chạy nằm tại thư mục images.

## 4. Kiểm tra trực tiếp khi nộp

| Tình huống | Cách kiểm tra |
|---|---|
| Xóa dữ liệu | Chọn bản ghi thử, đọc hộp thoại, thử cả Có và Không |
| Đính kèm ảnh | Dùng hộp thoại chọn PNG/JPG, gửi rồi tải lại từ tài khoản được phép |
| Lưu báo cáo | Chọn thư mục, thử hủy, thử tệp đang mở và mở CSV bằng Excel |
| Máy trình bày | Chạy với độ phân giải/DPI của máy, mở lần lượt các trang |
| Máy mới | Cài đúng framework/LocalDB, dùng bản nguồn đầy đủ và kiểm tra kết nối |

Các bước trực tiếp cần ghi nhận theo lần nghiệm thu thực tế; số ca tự động không thay thế việc kiểm tra trên máy trình bày.
