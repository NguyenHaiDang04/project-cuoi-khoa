# PHÂN TÍCH YÊU CẦU

## 1. Bài toán

Trung tâm Tin học Nova mở nhiều khóa và lớp. Nhân viên cần quản lý hồ sơ học viên, ghi danh vào lớp, lưu kết quả và tổng hợp tình hình đào tạo. Phần mềm xây dựng trên C# WinForms và SQL Server.

## 2. Người dùng

| Vai trò | Quyền |
|---|---|
| Quản trị viên | Quản lý nghiệp vụ, xóa bản ghi hợp lệ, đổi mật khẩu, đọc mọi phản hồi và cập nhật trạng thái |
| Nhân viên | Xem/thêm/sửa dữ liệu đào tạo, đăng ký, nhập điểm, xuất CSV, đổi mật khẩu và xem phần phản hồi mình gửi |

Quyền được kiểm tra tại BUS; chỉ ẩn hoặc khóa nút trên giao diện chưa đủ để thay thế kiểm tra quyền.

## 3. Chức năng

| Mã | Chức năng | Điều kiện chính |
|---|---|---|
| YC01 | Đăng nhập | Không chấp nhận trường trống, tài khoản sai hoặc đã khóa |
| YC02 | Học viên | Thêm/sửa/xóa/tìm theo mã, tên, điện thoại; chặn trùng mã |
| YC03 | Khóa học | Quản lý mã, tên, số giờ, học phí và hoạt động |
| YC04 | Lớp học | Chọn khóa, giảng viên, ngày học, sĩ số và trạng thái |
| YC05 | Đăng ký học | Chặn trùng, lớp đầy, lớp kết thúc hoặc quá ngày kết thúc |
| YC06 | Kết quả | Điểm từ 0 đến 10; tính trung bình và xếp loại |
| YC07 | Thống kê | Tổng hợp đăng ký hiệu lực, kết quả và học phí theo lớp |
| YC08 | Xuất CSV | Xuất danh sách, điểm và thống kê; hỗ trợ tiếng Việt |
| YC09 | Đổi mật khẩu | Kiểm tra mật khẩu cũ, độ dài và xác nhận |
| YC10 | Góp ý/Báo lỗi | Lưu nội dung, ảnh và trạng thái; phân quyền xem/xử lý |

## 4. Quy tắc nghiệp vụ

- Mã học viên, khóa và lớp không trùng trong từng bảng.
- Ngày sinh từ năm 1900 và trước hôm nay; điện thoại 8–15 chữ số, có thể có dấu + đầu.
- Ngày kết thúc lớp không trước ngày bắt đầu; sĩ số tối đa lớn hơn 0.
- Một học viên có tối đa một dòng đăng ký mỗi lớp, kể cả đã hủy.
- Khi đăng ký mới hoặc khôi phục, kiểm tra lại học viên, khóa/lớp, trạng thái, ngày và số chỗ.
- Trong ngày kết thúc vẫn được ghi danh nếu lớp còn chỗ và chưa ở trạng thái Kết thúc.
- Đăng ký có kết quả phải xóa kết quả trước khi hủy. Khóa ngoại bảo vệ dữ liệu liên quan.
- Lớp đã có đăng ký giữ nguyên khóa. Lớp thuộc khóa ngừng hoạt động vẫn được cập nhật giảng viên, ngày và trạng thái.
- Học phí được sao chép tại thời điểm đăng ký; thay học phí khóa không sửa lịch sử.
- Điểm TB = 0,4 × quá trình + 0,6 × cuối kỳ, làm tròn hai chữ số; từ 5 là Đạt.
- Thống kê không tính đăng ký đã hủy. Tổng học phí đăng ký không phải tổng tiền đã thu.
- Phản hồi nhận một ảnh PNG/JPG tối đa 5 MB, mỗi chiều tối đa 8000 pixel.

## 5. Dữ liệu

| Bảng | Nội dung và quan hệ |
|---|---|
| TaiKhoan | Người dùng, vai trò, trạng thái và mật khẩu đã băm |
| HocVien | Hồ sơ, thông tin liên hệ và trạng thái hoạt động |
| KhoaHoc | Nội dung đào tạo, số giờ và học phí |
| LopHoc | Thuộc một khóa, có giảng viên, lịch học và sĩ số |
| DangKy | Liên kết học viên với lớp, lưu học phí lúc ghi danh |
| KetQua | Một kết quả cho mỗi đăng ký |
| GopY | Người gửi, loại, chức năng, nội dung, ảnh và trạng thái |

## 6. Tổ chức mã nguồn

GUI nhận thao tác; DTO chứa dữ liệu; BUS kiểm tra; DAL thực hiện SQL có tham số. Thao tác ghi danh sử dụng giao dịch để tránh vượt sĩ số khi có nhiều yêu cầu đồng thời. Giao diện dùng control chuẩn của WinForms, bố cục chia bằng Panel và TableLayoutPanel.
