# CÁCH CHẠY CHƯƠNG TRÌNH VÀ KIỂM THỬ

## 1. Cần tải những gì?

Tải toàn bộ repo ở nhánh [hoc-vien](https://github.com/NguyenHaiDang04/project-cuoi-khoa/tree/hoc-vien): chọn **Code → Download ZIP**, giải nén rồi mở thư mục có `NovaCenter.sln`. Nhánh này có đủ ba module để chạy chung; tên nhánh thể hiện phần việc được phân công cho Đăng.

Nếu đang xem thư mục `NovaCenter` trên GitHub, trở về thư mục gốc của repo một cấp. Solution, Database và script kiểm thử nằm ở cấp cha.

```text
Thư mục gốc repo/
├── NovaCenter.sln              ← mở bằng Visual Studio
├── Verify.ps1                  ← chạy bộ kiểm thử tự động
├── README.md
├── Database/
│   ├── ScriptDB.sql
│   └── Schema.sql
├── NovaCenter/
│   ├── NovaCenter.csproj
│   ├── Program.cs
│   ├── App.config
│   ├── GUI/                    ← Form và Designer.cs
│   ├── BUS/
│   ├── DAL/
│   ├── DTO/
│   └── Tests/                  ← mã kiểm tra, được Verify.ps1 gọi
└── docs/
```

Chỉ tải các file `.cs` trong thư mục con sẽ thiếu project, cấu hình và script CSDL. Các thư mục `.vs`, `bin`, `obj` được tạo khi mở/build, không cần đưa lên GitHub. Form hiện tại không dùng tài nguyên trong `.resx`, nên không cần file đó để build. `Program.cs`, `.csproj`, `.sln` và hai file `Designer.cs` đã có.

## 2. Chuẩn bị máy

- Windows và Visual Studio có workload **.NET desktop development**.
- .NET Framework 4.8 Developer Pack/targeting pack.
- SQL Server Express LocalDB với instance `(localdb)\MSSQLLocalDB` để dùng cấu hình mặc định và chạy bộ kiểm thử.

Chương trình dùng C# và .NET Framework 4.8. Mở solution bằng Visual Studio để build ứng dụng WinForms này.

## 3. Chạy form để tự bấm kiểm tra

1. Mở `NovaCenter.sln`. Trên máy hiện tại, file nằm tại `D:\G\laptrinhnet\NovaCenter\NovaCenter.sln`.
2. Trong Solution Explorer, bấm phải project **NovaCenter → Set as Startup Project** nếu chưa được chọn.
3. Chọn **Build → Build Solution**. Nếu báo thiếu framework thì bổ sung .NET Framework 4.8 targeting pack trong Visual Studio Installer.
4. Nhấn **F5** hoặc **Ctrl+F5**. Chờ màn hình đăng nhập báo kết nối CSDL sẵn sàng.
5. Với CSDL mới, dùng `admin` / `Admin@123`. Nhân viên dùng `nhanvien` / `Nova@123`. Nếu đã đổi mật khẩu, dùng mật khẩu đã đổi.
6. Thử các tab Học viên, Khóa học, Lớp học, Đăng ký học, Kết quả học tập, Thống kê và Đổi mật khẩu.

Chương trình tự tạo `NovaCenterDB`, các bảng và dữ liệu mẫu trong lần chạy đầu. Không phải tạo CSDL bằng tay khi LocalDB và quyền kết nối hoạt động. Nếu dùng SQL Server khác, sửa chuỗi kết nối trong `NovaCenter/App.config` rồi build lại; bộ kiểm thử tự động vẫn yêu cầu LocalDB.

## 4. Chạy kiểm thử tự động

Đóng cửa sổ NovaCenter đang chạy trước khi build lại. Mở PowerShell và chạy hai dòng sau trên máy hiện tại:

```powershell
Set-Location -LiteralPath 'D:\G\laptrinhnet\NovaCenter'
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\Verify.ps1
```

Nếu dùng bản tải từ GitHub, thay đường dẫn ở dòng đầu bằng thư mục vừa giải nén có `Verify.ps1` và `NovaCenter.sln`. Tùy chọn ExecutionPolicy trong lệnh chỉ áp dụng cho tiến trình PowerShell vừa mở.

Script sẽ tự tìm MSBuild, build cấu hình Debug, tạo CSDL thử `Nova_Test_...`, chạy các thao tác form/BUS và đối chiếu dữ liệu SQL. Sau đó script dọn CSDL thử và lưu bằng chứng vào `TestOutput`. CSDL chạy thường `NovaCenterDB` được giữ riêng.

Chờ script kết thúc. Kết quả đúng của phiên bản hiện tại có dòng:

```text
RESULT: PASS (60 checks)
Evidence saved to ...\TestOutput
```

Mở `TestOutput/verification.txt` để xem từng ca. Thư mục này còn có tám ảnh màn hình và CSV mẫu. Bộ kiểm tra mở form ngoài vùng màn hình; không thấy cửa sổ chính hiện lên trong lúc kiểm tra là hành vi dự kiến.

Đây là bộ kiểm tra tùy chỉnh, được gọi qua `Program.cs` với tham số `--verify`. Test Explorer của Visual Studio không tự liệt kê 60 ca này. Chạy qua `Verify.ps1` để script chuẩn bị đúng CSDL thử.

## 5. Thử tay một luồng cơ bản

Dùng mã chưa tồn tại. Các thao tác tại đây ghi vào CSDL chạy thường, khác với dữ liệu tự động.

| Bước | Thao tác | Kết quả cần thấy |
|---|---|---|
| 1 | Bỏ trống đăng nhập, sau đó thử sai và đúng mật khẩu | Trống có ErrorProvider, sai bị chặn, đúng mở màn hình chính |
| 2 | Tab Học viên: Nhập mới, nhập HVDEMO, Nguyễn Minh Anh, 15/05/2004, Nam, 0901234567 rồi Lưu | Xuất hiện học viên mới |
| 3 | Tìm HVDEMO, chọn dòng, sửa địa chỉ rồi Lưu | Tìm lại thấy địa chỉ mới |
| 4 | Nhập mới, thêm trùng HVDEMO | Báo trùng và không tăng số dòng |
| 5 | Tạo khóa DEMO, 30 giờ, học phí 1.000.000 đ; tạo lớp DEMO-01, chọn khóa DEMO, ngày kết thúc sau ngày bắt đầu, sĩ số 2 | Khóa và lớp được lưu đúng liên kết |
| 6 | Đăng ký HVDEMO vào DEMO-01, sau đó đăng ký lại | Lần đầu thành công, lần sau bị chặn trùng |
| 7 | Đăng ký học viên thứ hai, sau đó thử người thứ ba | Người thứ ba bị chặn do lớp đầy |
| 8 | Chọn HVDEMO trong bảng kết quả của DEMO-01, nhập 8 và 9 | Điểm TB 8,60, xếp loại Đạt |
| 9 | Xem thống kê và xuất CSV | Lớp có hai đăng ký hiệu lực, tổng học phí 2.000.000 đ; CSV đọc được tiếng Việt |

Xem [ma trận kiểm thử](KE_HOACH_KIEM_THU.md) để ghi ngày, người thực hiện và kết quả thật cho các bước thử tay.

## 6. Đã đủ phần nào, còn thiếu bằng chứng nào?

| Hạng mục | Đối chiếu hiện tại |
|---|---|
| File chạy, Form và Designer | Có solution, project, Program, App.config, LoginForm/MainForm và Designer tương ứng |
| Mã nguồn ba thành viên | Có GUI, BUS, DAL, DTO cho đăng nhập/học viên, khóa/lớp, đăng ký/điểm/thống kê |
| CSDL | Có sáu bảng, khóa chính/ngoại, dữ liệu mẫu, script SQL và cơ chế khởi tạo |
| Yêu cầu YC01–YC09 của nhóm | Có phần xử lý tương ứng; bộ hiện tại chạy qua các luồng chính |
| Kiểm thử tự động | 60 ca gồm 45 ca chung và 15 ca bổ sung cho phần Đăng; log trong docs/images là bằng chứng đã lưu, TestOutput là kết quả lần bạn tự chạy |
| Tài liệu | Có README, phân tích yêu cầu, phân công theo file, ảnh sơ đồ phân công, hướng dẫn từng bước và ma trận kiểm thử |
| Chưa có bằng chứng thử tay | Phím Enter/Esc thật, xác nhận xóa Yes/No, Save/Cancel của hộp thoại lưu CSV và mở Excel, đóng/mở ứng dụng sau đổi mật khẩu, chạy trên máy thứ hai |
| Các ca biên chưa có ca tự động riêng | Ví dụ trùng mã khóa/lớp, số giờ/phí/sĩ số sai, giảm sĩ số dưới số đã đăng ký, đổi khóa của lớp có đăng ký, khôi phục vào lớp đầy/kết thúc, các mốc điểm 0/10 và dưới 5; xem chi tiết T09, T11, T15–T17 |

Đánh giá hiện tại: đủ cấu trúc và mã cho phạm vi cơ bản nhóm đã thống nhất, build và bộ tự động đạt. Cần hoàn thành các mục chưa thử trong ma trận trước khi ghi bài đã kiểm tra toàn bộ. Chưa có rubric cuối kỳ chính thức để xác nhận các yêu cầu ngoài bản phân tích của nhóm.

## 7. Khi chạy bị lỗi

| Biểu hiện | Cách xử lý |
|---|---|
| Không tìm thấy `Verify.ps1` hoặc solution | Chuyển về thư mục gốc repo, kiểm tra đã giải nén toàn bộ |
| `Install Visual Studio with .NET desktop development` | Bổ sung workload trong Visual Studio Installer; script cần MSBuild |
| Build báo thiếu reference assemblies `.NETFramework,Version=v4.8` | Bổ sung targeting pack .NET Framework 4.8 |
| Không kết nối được LocalDB | Kiểm tra đã cài SQL Server Express LocalDB và có instance MSSQLLocalDB; cài SQL Server/SSMS riêng chưa đồng nghĩa đã có LocalDB |
| Build không ghi được NovaCenter.exe | Đóng ứng dụng NovaCenter đang chạy rồi chạy lại |
| Đăng nhập bằng mật khẩu mẫu không được sau khi đã đổi | Dùng mật khẩu đã đổi, vì chương trình không tự đặt lại mật khẩu khi khởi động |
| Có dòng FAIL hoặc script báo lỗi | Đọc `TestOutput/verification.txt` nếu đã được tạo, gửi nguyên dòng FAIL/thông báo lỗi để xác định bước hỏng |

Bản kiểm thử mới nằm trên nhánh `hoc-vien`. Nếu tải lại bản ZIP đã tạo trước đợt cập nhật hoặc xem nhánh `main`, số ca và tài liệu có thể còn là bản cũ.
