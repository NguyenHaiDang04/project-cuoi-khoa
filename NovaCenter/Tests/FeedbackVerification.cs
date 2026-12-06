using System;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using NovaCenter.BUS;
using NovaCenter.DTO;
using NovaCenter.GUI;

namespace NovaCenter.Tests
{
    internal sealed partial class Verification
    {
        private void CheckFeedback(UserSession staff)
        {
            var employee = new FeedbackService(staff);
            var manager = new FeedbackService(admin);
            Reject<ArgumentException>(() => employee.Send("Báo lỗi","Học viên"," ","Nội dung","",null),
                "Feedback rejects a blank title without inserting a row.");
            Reject<ArgumentException>(() => employee.Send("Khác","Học viên","Tiêu đề","Nội dung","",null),
                "Feedback rejects an unsupported feedback type.");
            Reject<ArgumentException>(() => employee.Send("Báo lỗi","Học viên","Tiêu đề","Nội dung","anh.png",new byte[FeedbackService.MaxImageBytes+1]),
                "Feedback rejects images exceeding 5 MB.");
            Reject<ArgumentException>(() => employee.Send("Báo lỗi","Học viên","Tiêu đề","Nội dung","anh.png",new byte[] { 1,2,3 }),
                "Feedback rejects bytes that are not a readable image.");
            byte[] picture;
            using (var bitmap = new Bitmap(4,4))
            using (var stream = new MemoryStream()) {
                bitmap.Save(stream,ImageFormat.Png);
                picture = stream.ToArray();
            }
            int staffId = employee.Send("Báo lỗi","Học viên","Kiểm tra lưu thông tin","Tôi sửa số điện thoại rồi bấm Lưu.","anh.png",picture);
            int adminId = manager.Send("Góp ý cải thiện","Thống kê","Bố cục báo cáo","Tăng độ rộng cột học phí.","",null);
            Check(employee.List().Rows.Count == 1 && manager.List().Rows.Count == 2,
                "Staff sees only their feedback; admin sees all submissions.");
            Check(((byte[])employee.Detail(staffId)["Anh"]).SequenceEqual(picture),
                "Feedback attachment is persisted byte-for-byte in SQL Server.");
            Reject<ArgumentException>(() => employee.Detail(adminId),"Staff cannot read another account's feedback or attachment.");
            Reject<UnauthorizedAccessException>(() => employee.UpdateStatus(staffId,"Đã xử lý"),
                "Staff cannot change feedback processing status.");
            manager.UpdateStatus(staffId,"Đang xử lý");
            Check((string)employee.Detail(staffId)["TrangThai"] == "Đang xử lý",
                "Admin status updates are visible to the submitting employee.");
            Reject<ArgumentException>(() => manager.UpdateStatus(staffId,"Sai"),
                "Feedback status is checked before updating SQL.");

            using (var feedback = new FeedbackForm(staff,"Học viên") {
                StartPosition=FormStartPosition.Manual,Location=new Point(-15000,-15000),ShowInTaskbar=false
            }) {
                feedback.Show();
                Application.DoEvents();
                var flags = BindingFlags.Instance | BindingFlags.NonPublic;
                var titleInput = (TextBox)typeof(FeedbackForm).GetField("title",flags).GetValue(feedback);
                var detailInput = (TextBox)typeof(FeedbackForm).GetField("detail",flags).GetValue(feedback);
                titleInput.Text = "Góp ý bố cục trang học viên";
                detailInput.Text = "Tôi muốn xem thông tin học viên rõ hơn khi thu nhỏ cửa sổ.";
                Capture(feedback,"09_feedback.png");
                Get<Button>(feedback,"btnSubmitFeedback").PerformClick();
                Check(employee.List().Rows.Count == 2 && titleInput.Text == "" && detailInput.Text == "",
                    "Feedback dialog submits through BUS and resets inputs only after success.");
            }
            using (var inbox = new FeedbackForm(admin,"Học viên") {
                StartPosition=FormStartPosition.Manual,Location=new Point(-15000,-15000),ShowInTaskbar=false
            }) {
                inbox.Show();
                var flags = BindingFlags.Instance | BindingFlags.NonPublic;
                var pages = (TabControl)typeof(FeedbackForm).GetField("pages",flags).GetValue(inbox);
                pages.SelectedIndex = 1;
                Application.DoEvents();
                var list = Get<DataGridView>(inbox,"gridFeedback");
                Check(list.Rows.Count == 3,"Admin inbox loads persisted feedback from all users.");
                list.CurrentCell = list.Rows[0].Cells[1];
                Application.DoEvents();
                var description = (TextBox)typeof(FeedbackForm).GetField("receivedDetail",flags).GetValue(inbox);
                Check(description.Text.Contains("thu nhỏ"),"Selecting an inbox row displays its full description.");
                Capture(inbox,"10_feedback_inbox.png");
            }
            NovaCenter.DAL.DatabaseInitializer.Ensure();
            Check(manager.List().Rows.Count == 3 && ((byte[])employee.Detail(staffId)["Anh"]).SequenceEqual(picture),
                "Reinitialization preserves feedback and image attachments.");
        }

        private void CheckWorkspaceLayout()
        {
            Size original = form.Size;
            var tabs = Find<TabControl>("tabs");
            int selected = tabs.SelectedIndex;
            form.Size = form.MinimumSize;
            Application.DoEvents();
            string[] pages = { "tabStudents", "tabCourses", "tabClasses", "tabEnrollments", "tabResults" };
            string[] saves = { "btnSaveStudent", "btnSaveCourse", "btnSaveClass", "btnEnroll", "btnSaveResult" };
            string[] grids = { "gridStudents", "gridCourses", "gridClasses", "gridEnrollments", "gridResults" };
            for (int i = 0; i < pages.Length; i++) {
                Tab(pages[i]);
                var save = Find<Button>(saves[i]);
                Check(save.Visible && save.Height >= 40 && save.Parent.ClientRectangle.Contains(save.Bounds)
                    && Find<DataGridView>(grids[i]).Height >= 100,
                    "Minimum-size layout keeps the table and action button visible: " + pages[i]);
            }
            Tab("tabStudents");
            foreach (string name in new[] { "btnSearch", "btnExportStudents", "btnNewStudent" }) {
                var button = Find<Button>(name);
                Check(button.Height >= 40 && button.Parent.ClientRectangle.Contains(button.Bounds),
                    "Search toolbar button is fully visible: " + name);
            }
            Capture(form,"11_small_window.png");
            // Check every button through its ancestors: a parent may also be clipped.
            foreach (Size size in new[] { new Size(1120,720), new Size(1366,768), new Size(1600,900) }) {
                form.Size = size;
                foreach (TabPage page in tabs.TabPages) {
                    tabs.SelectedTab = page;
                    Application.DoEvents();
                    Check(PageButtonsFit(page), "All page buttons fit at " + size.Width + "x" + size.Height + ": " + page.Name);
                }
                Tab("tabReports");
                Capture(form,"12_report_" + size.Width + ".png");
            }
            form.Size = original;
            tabs.SelectedIndex = selected;
            Application.DoEvents();
        }

        private bool PageButtonsFit(Control parent)
        {
            foreach (Control child in parent.Controls) {
                var button = child as Button;
                if (button != null && button.Visible) {
                    Rectangle bounds = button.RectangleToScreen(button.ClientRectangle);
                    for (Control container = button.Parent; container != null; container = container.Parent)
                        if (!container.RectangleToScreen(container.ClientRectangle).Contains(bounds)) return false;
                    int textWidth = TextRenderer.MeasureText(button.Text, button.Font, Size.Empty,
                        TextFormatFlags.SingleLine | TextFormatFlags.NoPadding).Width;
                    if (button.ClientSize.Width < textWidth + 16) return false;
                }
                if (!PageButtonsFit(child)) return false;
            }
            return true;
        }
    }
}
