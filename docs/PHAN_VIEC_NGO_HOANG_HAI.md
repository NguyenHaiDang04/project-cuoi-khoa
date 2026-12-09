# PHẦN VIỆC NGÔ HOÀNG HẢI

**Sinh viên:** Ngô Hoàng Hải — **Mã sinh viên:** 24810320650 — **Lớp:** D19QTANM1.

**Đề tài:** Quản lý học viên tại Trung tâm Tin học Nova.

**Phạm vi:** Đăng ký học, kết quả học tập, thống kê và xuất CSV.

## Cách sử dụng gói

Gói này chỉ chứa mã của module và bản hướng dẫn phần việc. Project, CSDL, đối tượng dữ liệu và giao diện chung dùng từ repo gốc. Không chép đè các file dùng chung từ bản tải cũ.

1. Giải nén gói vào một thư mục riêng.
2. Cập nhật repo gốc từ nhánh hoc-vien có giao diện mới. Lưu phần đang làm của mình trước khi cập nhật.
3. Chép **nội dung bên trong ma-nguon** vào thư mục repo có NovaCenter.sln, giữ nguyên cấu trúc thư mục.
4. Mở solution, chọn cấu hình Release, Build rồi chạy thử module.
5. Làm việc trên nhánh **dang-ky-diem**. Đọc git diff, kiểm tra và hoàn thiện phần phụ trách trước khi commit/push bằng tài khoản của mình.

Tệp đã giống bản trên repo không tạo thay đổi mới trong Git. Gói bàn giao là mã nguồn theo phần việc, không tự tạo commit hoặc thay đổi thông tin tác giả.

## Tệp thuộc gói

- NovaCenter/BUS/StudyService.cs
- NovaCenter/DAL/StudyRepository.cs
- NovaCenter/GUI/MainForm.Study.cs

Danh sách đầy đủ và SHA-256 nằm trong DANH_SACH_TEP.txt.

## Nội dung cần kiểm tra

- Đăng ký trùng, lớp đầy/kết thúc, hủy và khôi phục đăng ký.
- Nhập điểm 8 và 9, kiểm tra điểm TB 8,60 và xếp loại Đạt.
- Đối chiếu số liệu lớp, học phí lịch sử và báo cáo CSV.
- Đọc luồng GUI → StudyService → StudyRepository → SQL.

## Kiểm tra sau khi ghép

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\Verify.ps1 -Configuration Release
```

Bản tích hợp đạt 113/113 kiểm tra tự động. Kiểm tra lại sau khi sửa module; tự thử hộp thoại chọn/lưu tệp và máy trình bày.
