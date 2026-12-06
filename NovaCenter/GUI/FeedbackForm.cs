using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using NovaCenter.BUS;
using NovaCenter.DTO;

namespace NovaCenter.GUI
{
    // One dialog: send feedback, then track it in the second tab.
    internal sealed class FeedbackForm : Form
    {
        private readonly FeedbackService service;
        private readonly Label message = new Label();
        private readonly ComboBox type = new ComboBox(), module = new ComboBox(), state = new ComboBox();
        private readonly TextBox title = new TextBox(), detail = new TextBox(), receivedDetail = new TextBox();
        private readonly Label attachmentLabel = new Label(), receivedFile = new Label();
        private readonly DataGridView grid = new DataGridView();
        private readonly TabControl pages = new TabControl();
        private byte[] attachment;
        private string attachmentName = "";
        private int selectedId;
        private bool loading;

        public FeedbackForm(UserSession session, string currentModule)
        {
            service = new FeedbackService(session);
            Text = "NOVA — Góp ý / Báo lỗi";
            Font = new Font("Segoe UI", 10.5F);
            BackColor = AppTheme.Background;
            ClientSize = new Size(920, 750);
            MinimumSize = new Size(800, 700);
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            var logo = new PictureBox { SizeMode = PictureBoxSizeMode.Zoom, Dock = DockStyle.Left, Width = 54 };
            Branding.Apply(this, logo);
            var header = new Panel { Dock = DockStyle.Top, Height = 90, Padding = new Padding(18) };
            var caption = AppTheme.Label("  Góp ý / Báo lỗi", 22, true);
            header.Controls.Add(caption);
            header.Controls.Add(logo);
            message.Dock = DockStyle.Bottom;
            message.Height = 44;
            message.Padding = new Padding(16, 6, 16, 6);
            message.BackColor = Color.FromArgb(230, 246, 239);
            pages.Dock = DockStyle.Fill;
            pages.Padding = new Point(16, 8);
            var sendPage = new TabPage("Gửi phản hồi") { BackColor = Color.White, Padding = new Padding(14) };
            var listPage = new TabPage(session.IsAdmin ? "Phản hồi đã nhận" : "Phản hồi của tôi") {
                BackColor = Color.White, Padding = new Padding(14)
            };
            pages.TabPages.AddRange(new[] { sendPage, listPage });
            Controls.Add(pages);
            Controls.Add(header);
            Controls.Add(message);

            type.DropDownStyle = module.DropDownStyle = state.DropDownStyle = ComboBoxStyle.DropDownList;
            type.Items.AddRange(FeedbackService.Types);
            type.SelectedIndex = 0;
            module.Items.AddRange(new[] { "Học viên", "Khóa học", "Lớp học", "Đăng ký học", "Kết quả học tập", "Thống kê", "Đổi mật khẩu", "Khác" });
            module.SelectedItem = currentModule;
            if (module.SelectedIndex < 0) module.SelectedIndex = 7;
            title.MaxLength = 150;
            detail.MaxLength = 4000;
            detail.Multiline = true;
            detail.ScrollBars = ScrollBars.Vertical;
            detail.AcceptsReturn = true;
            var form = AppTheme.Columns(1);
            form.RowCount = 6;
            form.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));
            form.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));
            form.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));
            form.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            form.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
            form.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
            form.Controls.Add(AppTheme.Field("Loại phản hồi", type), 0, 0);
            form.Controls.Add(AppTheme.Field("Chức năng liên quan", module), 0, 1);
            form.Controls.Add(AppTheme.Field("Tiêu đề", title), 0, 2);
            var detailField = AppTheme.Field("Mô tả lỗi, các bước đã làm hoặc đề xuất cải thiện", detail);
            detail.Dock = DockStyle.Fill;
            detailField.Controls.SetChildIndex(detail, 0);
            form.Controls.Add(detailField, 0, 3);
            var attachments = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
            var choose = new Button { Text = "Đính kèm ảnh", Width = 170 };
            var remove = new Button { Text = "Bỏ ảnh", Width = 100 };
            AppTheme.Button(choose);
            AppTheme.Button(remove);
            choose.Click += ChooseAttachmentClick;
            remove.Click += (sender, e) => { attachment = null; attachmentName = ""; UpdateAttachmentLabel(); };
            attachmentLabel.AutoSize = true;
            attachmentLabel.Padding = new Padding(4, 15, 0, 0);
            UpdateAttachmentLabel();
            attachments.Controls.AddRange(new Control[] { choose, remove, attachmentLabel });
            form.Controls.Add(attachments, 0, 4);
            var submit = new Button { Name = "btnSubmitFeedback", Text = "Gửi phản hồi", Width = 175 };
            var cancel = new Button { Text = "Đóng", Width = 150 };
            AppTheme.Button(submit, true);
            AppTheme.Button(cancel);
            submit.Click += SendClick;
            cancel.Click += (sender, e) => Close();
            CancelButton = cancel;
            form.Controls.Add(AppTheme.Actions(submit, cancel), 0, 5);
            sendPage.Controls.Add(form);

            var list = AppTheme.Columns(1);
            list.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
            list.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            list.RowStyles.Add(new RowStyle(SizeType.Absolute, 155));
            list.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
            list.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
            var refresh = new Button { Text = "Tải lại danh sách", Width = 190 };
            AppTheme.Button(refresh);
            refresh.Click += (sender, e) => Ui.Run(message, LoadFeedback);
            list.Controls.Add(AppTheme.Actions(refresh), 0, 0);
            AppTheme.Grid(grid);
            grid.Name = "gridFeedback";
            grid.CurrentCellChanged += FeedbackSelected;
            list.Controls.Add(grid, 0, 1);
            receivedDetail.Multiline = true;
            receivedDetail.ReadOnly = true;
            receivedDetail.Dock = DockStyle.Fill;
            receivedDetail.ScrollBars = ScrollBars.Vertical;
            list.Controls.Add(receivedDetail, 0, 2);
            var files = new Panel { Dock = DockStyle.Fill };
            receivedFile.Dock = DockStyle.Fill;
            receivedFile.TextAlign = ContentAlignment.MiddleLeft;
            receivedFile.AutoEllipsis = true;
            var download = new Button { Text = "Lưu ảnh đính kèm", Width = 190, Dock = DockStyle.Right };
            AppTheme.Button(download);
            download.Click += DownloadClick;
            files.Controls.Add(receivedFile);
            files.Controls.Add(download);
            list.Controls.Add(files, 0, 3);
            state.Items.AddRange(FeedbackService.States);
            state.SelectedIndex = 0;
            state.Enabled = session.IsAdmin;
            state.Width = 220;
            var update = new Button { Text = "Cập nhật trạng thái", Width = 220, Visible = session.IsAdmin };
            AppTheme.Button(update, true);
            update.Click += UpdateStatusClick;
            var status = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, Padding = new Padding(4, 4, 0, 0) };
            status.Controls.AddRange(new Control[] { state, update });
            list.Controls.Add(status, 0, 4);
            listPage.Controls.Add(list);
            pages.SelectedIndexChanged += (sender, e) => { if (pages.SelectedIndex == 1) Ui.Run(message, LoadFeedback); };
            Shown += (sender, e) => title.Focus();
            Rectangle desktop = Screen.PrimaryScreen.WorkingArea;
            Size = new Size(Math.Min(Width, desktop.Width - 24), Math.Min(Height, desktop.Height - 24));
        }

        private void UpdateAttachmentLabel()
        {
            attachmentLabel.Text = attachment == null ? "Không bắt buộc • PNG/JPG, tối đa 5 MB" : attachmentName;
        }

        private void ChooseAttachmentClick(object sender, EventArgs e)
        {
            Ui.Run(message, () => {
                using (var dialog = new OpenFileDialog { Filter = "Ảnh PNG/JPG|*.png;*.jpg;*.jpeg", CheckFileExists = true }) {
                    if (dialog.ShowDialog(this) != DialogResult.OK) return;
                    var info = new FileInfo(dialog.FileName);
                    if (info.Length > FeedbackService.MaxImageBytes) throw new ArgumentException("Ảnh đính kèm tối đa 5 MB.");
                    attachment = File.ReadAllBytes(dialog.FileName);
                    attachmentName = Path.GetFileName(dialog.FileName);
                    UpdateAttachmentLabel();
                }
            });
        }

        private void SendClick(object sender, EventArgs e)
        {
            Ui.Run(message, () => {
                int id = service.Send(type.Text, module.Text, title.Text, detail.Text, attachmentName, attachment);
                title.Clear();
                detail.Clear();
                attachment = null;
                attachmentName = "";
                UpdateAttachmentLabel();
                Ui.Notice(message, "Đã gửi phản hồi #" + id + ". Bạn có thể theo dõi trong tab danh sách.");
            });
        }

        private void LoadFeedback()
        {
            loading = true;
            try {
                Ui.Grid(grid, service.List(), "Id", "Ngày gửi", "Người gửi", "Loại", "Chức năng", "Tiêu đề", "Trạng thái");
                grid.CurrentCell = null;
                grid.ClearSelection();
                selectedId = 0;
                receivedDetail.Clear();
                receivedFile.Text = "Chọn phản hồi để xem nội dung.";
            }
            finally { loading = false; }
            Ui.Notice(message, "Đã tải " + grid.Rows.Count + " phản hồi.");
        }

        private void FeedbackSelected(object sender, EventArgs e)
        {
            if (loading || Ui.Row(grid) == null) return;
            Ui.Run(message, () => {
                selectedId = (int)Ui.Row(grid)["Id"];
                DataRow row = service.Detail(selectedId);
                receivedDetail.Text = (string)row["NoiDung"];
                receivedFile.Text = string.IsNullOrEmpty((string)row["TenAnh"]) ? "Không có ảnh đính kèm." : (string)row["TenAnh"];
                state.SelectedItem = row["TrangThai"];
            });
        }

        private void UpdateStatusClick(object sender, EventArgs e)
        {
            Ui.Run(message, () => {
                if (selectedId <= 0) throw new ArgumentException("Chọn phản hồi cần cập nhật.");
                service.UpdateStatus(selectedId, state.Text);
                LoadFeedback();
                Ui.Notice(message, "Đã cập nhật trạng thái phản hồi.");
            });
        }

        private void DownloadClick(object sender, EventArgs e)
        {
            Ui.Run(message, () => {
                if (selectedId <= 0) throw new ArgumentException("Chọn một phản hồi trước.");
                DataRow row = service.Detail(selectedId);
                if (row["Anh"] == DBNull.Value) throw new ArgumentException("Phản hồi này không có ảnh đính kèm.");
                using (var dialog = new SaveFileDialog { Filter = "Ảnh|*.png;*.jpg;*.jpeg", FileName = Path.GetFileName((string)row["TenAnh"]) }) {
                    if (dialog.ShowDialog(this) != DialogResult.OK) return;
                    File.WriteAllBytes(dialog.FileName, (byte[])row["Anh"]);
                    Ui.Notice(message, "Đã lưu ảnh đính kèm.");
                }
            });
        }
    }
}
