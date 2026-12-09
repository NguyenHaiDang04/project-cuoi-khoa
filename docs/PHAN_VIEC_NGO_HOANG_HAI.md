# PHẦN VIỆC NGÔ HOÀNG HẢI

**Sinh viên:** Ngô Hoàng Hải — **Mã sinh viên:** 24810320650 — **Lớp:** D19QTANM1.

**Đề tài:** Quản lý học viên tại Trung tâm Tin học Nova.

## 1. Phạm vi

Đăng ký học, quản lý kết quả học tập, thống kê và xuất báo cáo CSV. Hai bảng chính là `DangKy` và `KetQua`; dữ liệu liên kết với học viên, lớp và khóa học.

## 2. Đăng ký học

Người dùng chọn học viên và lớp, bấm **Đăng ký vào lớp**. Danh sách hiển thị ngày đăng ký, mức học phí lúc ghi danh và trạng thái.

- Chặn đăng ký trùng, lớp đầy, lớp kết thúc hoặc quá ngày kết thúc.
- Kiểm tra trạng thái học viên và khóa học trước khi ghi danh.
- Cho phép cập nhật trạng thái Đang học, Hoàn thành, Đã hủy.
- Khôi phục đăng ký đã hủy phải kiểm tra lại lớp và số chỗ còn lại.
- Đăng ký có kết quả phải xóa kết quả trước khi hủy.
- Sử dụng giao dịch SQL để kiểm tra số chỗ và lưu trong cùng một lượt.

![Màn hình đăng ký học](images/05_enrollment.png)

Ảnh minh họa cả danh sách đăng ký và thông báo từ chối khi lớp đã đủ sĩ số.

## 3. Kết quả học tập

Chọn lớp, chọn học viên trong bảng rồi nhập điểm quá trình, điểm cuối kỳ và ghi chú. Bấm **Lưu kết quả** để ghi dữ liệu.

- Điểm từ 0 đến 10; ghi chú tối đa 200 ký tự.
- Điểm trung bình = 40% điểm quá trình + 60% điểm cuối kỳ, làm tròn hai chữ số.
- Điểm trung bình từ 5 được xếp loại Đạt.
- Ví dụ: quá trình 8, cuối kỳ 9 cho trung bình 8,60.
- Quản trị viên được xóa kết quả hợp lệ; nhân viên không được xóa.

![Màn hình kết quả học tập](images/06_results.png)

## 4. Thống kê và xuất báo cáo

Màn hình tổng hợp sĩ số, số đăng ký, số hoàn thành, số đã có điểm, số đạt và học phí đăng ký theo lớp.

- Không tính đăng ký Đã hủy trong số liệu hiệu lực và tổng học phí.
- Giữ mức học phí tại thời điểm ghi danh, không đổi theo học phí khóa hiện tại.
- Tổng học phí đăng ký không phải tổng tiền đã thu.
- Bấm **Cập nhật thống kê** để tải lại số liệu, **Xuất báo cáo CSV** để chọn nơi lưu tệp.
- CSV hỗ trợ tiếng Việt, dấu phẩy/dấu nháy trong nội dung và xử lý ô có dạng công thức.

![Màn hình thống kê và xuất báo cáo](images/07_report.png)

Các ảnh là ảnh giao diện chụp trong lượt kiểm thử với dữ liệu mẫu. Dữ liệu trên Git gồm mã nguồn, script tạo bảng và dữ liệu mẫu; CSDL sử dụng thực tế trên mỗi máy không được đưa lên Git.

## 5. Tệp xử lý

| Tệp | Nhiệm vụ |
|---|---|
| [MainForm.Study.cs](../NovaCenter/GUI/MainForm.Study.cs) | Các nút đăng ký, cập nhật trạng thái, nhập điểm và thống kê |
| [StudyService.cs](../NovaCenter/BUS/StudyService.cs) | Kiểm tra quyền, đầu vào, trạng thái và điểm |
| [StudyRepository.cs](../NovaCenter/DAL/StudyRepository.cs) | SQL, giao dịch ghi danh, lưu kết quả và tổng hợp báo cáo |
| [CsvExporter.cs](../NovaCenter/BUS/CsvExporter.cs) | Xuất CSV dùng chung |
| [Schema.sql](../Database/Schema.sql) | Bảng DangKy/KetQua, khóa ngoại, điểm trung bình và dữ liệu mẫu |

Luồng xử lý: **thao tác trên form → BUS kiểm tra → DAL đọc/ghi SQL → nạp lại bảng → thông báo**.

## 6. Kiểm tra

Kiểm tra đăng ký trùng, lớp đầy/kết thúc, hủy/khôi phục, hai yêu cầu tranh chỗ cuối; điểm 0/10 và điểm sai; trung bình 8,60; thống kê loại đăng ký hủy; học phí lịch sử và CSV tiếng Việt.

Bản tích hợp có nhật ký **113/113 kiểm tra tự động đạt** tại [verification.txt](images/verification.txt). Khi thay đổi mã nguồn, chạy lại bộ kiểm tra; hộp thoại lưu tệp, mở CSV bằng Excel và máy trình bày cần kiểm tra trực tiếp.

[Hướng dẫn nhóm](HUONG_DAN_THUC_HIEN.md) · [README](../README.md)
