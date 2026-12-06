# BỐ CỤC VÀ CÁCH ĐỌC CODE GIAO DIỆN

## 1. Nguyên tắc

Menu xanh navy bên trái; mục được chọn có nền xanh dương. Tiêu đề trang ở trên, bảng ở giữa, phần nhập ở dưới và thông báo ở cuối cửa sổ. Nút chính màu xanh, thao tác xóa có màu đỏ. Dùng control có sẵn của WinForms, không cài thư viện giao diện ngoài.

## 2. Các tệp

| Tệp | Nhiệm vụ |
|---|---|
| AppTheme.cs | Màu, chữ, nút, bảng và đo chiều rộng nút |
| MainForm.Designer.cs | Khởi tạo control và nối sự kiện |
| MainForm.Layout.cs | Menu, các trang và TableLayoutPanel |
| MainForm.Students/Training/Study/Password.cs | Xử lý theo chức năng |
| LoginForm.Designer.cs | Màn hình đăng nhập |
| FeedbackForm.cs | Gửi và đọc phản hồi |
| Branding.cs | Nạp logo và icon đã nhúng trong exe |

MainForm được chia thành nhiều file partial nhưng vẫn là một form. ConfigureWorkspace tái bố trí control sau InitializeComponent. Muốn sửa vị trí lúc chạy, chỉnh MainForm.Layout.cs. Khi thêm control bằng Designer, đưa control vào ô bố cục tương ứng.

## 3. Bố trí nút

Mỗi nút được đo theo nội dung và font, cộng phần đệm. Thanh công cụ dùng TableLayoutPanel: phần mô tả nhận chỗ còn lại, mỗi nút có cột riêng đủ rộng. Không dùng chiều rộng cố định cho cả nhóm nút vì có thể cắt nút bên trái.

Bảng dùng thanh cuộn khi dữ liệu nhiều. Cửa sổ có kích thước tối thiểu để vùng nhập và nút không bị che.

## 4. Luồng sự kiện

**Bấm nút → đọc ô nhập → gọi BUS → DAL lưu SQL → tải lại bảng → thông báo.**

Ui.Run xử lý lỗi chung. Trong Run(lblMessage, () => { ... }), phần trong ngoặc nhọn là các bước của nút; lỗi được hiện bằng lblMessage. AppTheme chỉ định dạng giao diện, không truy vấn CSDL.

## 5. Kiểm tra giao diện

Các nút trên 7 trang được kiểm tra qua cả vùng chứa cha tại 1120×720, 1366×768 và 1600×900. Cần mở chương trình trên máy trình bày để kiểm tra thêm DPI, hộp thoại chọn/lưu tệp và nội dung thực tế.
