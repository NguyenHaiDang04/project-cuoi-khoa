using System;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using NovaCenter.DAL;
using NovaCenter.DTO;

namespace NovaCenter.BUS
{
    internal sealed class FeedbackService
    {
        public static readonly string[] Types = { "Báo lỗi", "Góp ý cải thiện" };
        public static readonly string[] States = { "Mới", "Đang xử lý", "Đã xử lý" };
        public const int MaxImageBytes = 5 * 1024 * 1024;
        private readonly UserSession session;
        private readonly FeedbackRepository repository = new FeedbackRepository();

        public FeedbackService(UserSession session) { this.session = session; }

        public int Send(string type, string module, string title, string detail, string fileName, byte[] image)
        {
            AuthService.Guard(session);
            if (!Types.Contains(type)) throw new ArgumentException("Chọn loại phản hồi.");
            module = Validation.Required(module, 50, "chức năng liên quan");
            title = Validation.Required(title, 150, "tiêu đề");
            detail = Validation.Required(detail, 4000, "mô tả chi tiết");
            fileName = image == null ? "" : Path.GetFileName(fileName ?? "");
            if (image != null) {
                if (image.Length == 0 || image.Length > MaxImageBytes || fileName.Length == 0 || fileName.Length > 150)
                    throw new ArgumentException("Chọn ảnh PNG/JPG, tên tối đa 150 ký tự và dung lượng tối đa 5 MB.");
                try {
                    using (var stream = new MemoryStream(image))
                    using (var picture = Image.FromStream(stream, false, true)) {
                        if ((picture.RawFormat.Guid != ImageFormat.Png.Guid && picture.RawFormat.Guid != ImageFormat.Jpeg.Guid)
                            || picture.Width > 8000 || picture.Height > 8000)
                            throw new ArgumentException("Ảnh cần là PNG/JPG và mỗi chiều không quá 8000 pixel.");
                    }
                }
                catch (OutOfMemoryException) { throw new ArgumentException("Không đọc được ảnh đính kèm."); }
            }
            return repository.Insert(session.Id, type, module, title, detail, fileName, image);
        }

        public DataTable List()
        {
            AuthService.Guard(session);
            return repository.List(session.Id, session.IsAdmin);
        }

        public DataRow Detail(int id)
        {
            AuthService.Guard(session);
            DataTable table = repository.Detail(id, session.Id, session.IsAdmin);
            if (table.Rows.Count == 0) throw new ArgumentException("Không tìm thấy phản hồi bạn được phép xem.");
            return table.Rows[0];
        }

        public void UpdateStatus(int id, string status)
        {
            AuthService.Guard(session, true);
            if (!States.Contains(status)) throw new ArgumentException("Chọn trạng thái hợp lệ.");
            repository.UpdateStatus(id, status);
        }
    }
}
