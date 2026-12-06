using System;
using System.Drawing;
using System.Windows.Forms;

namespace NovaCenter.GUI
{
    internal partial class MainForm
    {
        private readonly Button[] navigation = new Button[7];
        private Label pageTitle, pageDescription;
        private readonly string[] pageNames = {
            "Học viên", "Khóa học", "Lớp học", "Đăng ký học", "Kết quả học tập", "Thống kê", "Đổi mật khẩu"
        };
        private readonly string[] pageDescriptions = {
            "Quản lý hồ sơ học viên của trung tâm",
            "Nội dung đào tạo, thời lượng và học phí",
            "Mở lớp, phân công giảng viên và theo dõi sĩ số",
            "Ghi danh học viên vào lớp và cập nhật trạng thái",
            "Nhập điểm và theo dõi kết quả từng học viên",
            "Tổng hợp hoạt động đào tạo và xuất báo cáo CSV",
            "Cập nhật mật khẩu cho tài khoản đang sử dụng"
        };

        private void ConfigureWorkspace()
        {
            SuspendLayout();
            Font = new Font("Segoe UI", 10.5F);
            BackColor = AppTheme.Background;
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            MinimumSize = new Size(1120, 720);
            ClientSize = new Size(1380, 850);
            Rectangle desktop = Screen.PrimaryScreen.WorkingArea;
            Size = new Size(Math.Min(Width, desktop.Width - 24), Math.Min(Height, desktop.Height - 24));
            Controls.Clear();

            var sidebar = new Panel { Dock = DockStyle.Left, Width = 220, BackColor = AppTheme.Navy };
            var brand = new Panel { Dock = DockStyle.Top, Height = 140 };
            brandLogo.Location = new Point(20, 24);
            brandLogo.Size = new Size(54, 54);
            var name = AppTheme.Label("NOVA", 23F, true);
            name.Dock = DockStyle.None;
            name.SetBounds(84, 23, 125, 52);
            name.ForeColor = Color.White;
            var subtitle = AppTheme.Label("Trung tâm tin học", 11F);
            subtitle.Dock = DockStyle.None;
            subtitle.SetBounds(24, 85, 180, 30);
            subtitle.ForeColor = Color.FromArgb(197, 218, 239);
            brand.Controls.AddRange(new Control[] { brandLogo, name, subtitle });

            var menu = new FlowLayoutPanel {
                Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown,
                WrapContents = false, AutoScroll = true, Padding = new Padding(10, 0, 10, 0)
            };
            for (int i = 0; i < 6; i++) {
                int index = i;
                navigation[i] = MenuButton(pageNames[i]);
                navigation[i].Click += (sender, e) => tabs.SelectedIndex = index;
                menu.Controls.Add(navigation[i]);
            }
            var bottom = new FlowLayoutPanel {
                Dock = DockStyle.Bottom, Height = 184, FlowDirection = FlowDirection.TopDown,
                WrapContents = false, Padding = new Padding(10, 4, 10, 6)
            };
            var feedback = MenuButton("Góp ý / Báo lỗi");
            feedback.Name = "btnFeedback";
            feedback.Click += OpenFeedbackClick;
            navigation[6] = MenuButton(pageNames[6]);
            navigation[6].Click += (sender, e) => tabs.SelectedIndex = 6;
            StyleMenuButton(btnLogout);
            bottom.Controls.AddRange(new Control[] { feedback, navigation[6], btnLogout });
            sidebar.Controls.Add(menu);
            sidebar.Controls.Add(bottom);
            sidebar.Controls.Add(brand);

            var content = new TableLayoutPanel {
                Dock = DockStyle.Fill, Padding = new Padding(20, 0, 20, 0),
                ColumnCount = 1, RowCount = 3, BackColor = AppTheme.Background
            };
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 112));
            content.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
            var header = AppTheme.Columns(2);
            header.ColumnStyles[0].Width = 63;
            header.ColumnStyles[1].Width = 37;
            var heading = new Panel { Dock = DockStyle.Fill };
            pageTitle = AppTheme.Label("Học viên", 25F, true);
            pageTitle.Dock = DockStyle.Top;
            pageTitle.Height = 62;
            pageDescription = AppTheme.Label(pageDescriptions[0], 10.5F);
            pageDescription.Dock = DockStyle.Top;
            pageDescription.Height = 30;
            pageDescription.ForeColor = AppTheme.Muted;
            heading.Controls.Add(pageDescription);
            heading.Controls.Add(pageTitle);
            var account = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10, 15, 0, 5) };
            lblUser.Dock = DockStyle.Top;
            lblUser.Height = 36;
            lblUser.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblUser.ForeColor = AppTheme.Navy;
            lblUser.TextAlign = ContentAlignment.MiddleRight;
            AppTheme.Button(btnReload);
            btnReload.Dock = DockStyle.Bottom;
            btnReload.Height = 36;
            account.Controls.Add(lblUser);
            account.Controls.Add(btnReload);
            header.Controls.Add(heading, 0, 0);
            header.Controls.Add(account, 1, 0);
            tabs.Dock = DockStyle.Fill;
            tabs.Margin = Padding.Empty;
            // The sidebar controls the standard TabControl; keep its header minimal.
            tabs.Appearance = TabAppearance.FlatButtons;
            tabs.SizeMode = TabSizeMode.Fixed;
            tabs.ItemSize = new Size(1, 1);
            tabs.TabStop = false;
            tabs.SizeChanged += HideTabHeader;
            tabs.SelectedIndexChanged += WorkspacePageChanged;
            foreach (TabPage page in tabs.TabPages) {
                page.BackColor = AppTheme.Background;
                page.UseVisualStyleBackColor = false;
                page.Padding = Padding.Empty;
            }
            lblMessage.Dock = DockStyle.Fill;
            lblMessage.Margin = new Padding(0, 6, 0, 4);
            lblMessage.BorderStyle = BorderStyle.None;
            lblMessage.BackColor = Color.FromArgb(230, 246, 239);
            lblMessage.Font = new Font("Segoe UI", 10F);
            content.Controls.Add(header, 0, 0);
            content.Controls.Add(tabs, 0, 1);
            content.Controls.Add(lblMessage, 0, 2);
            Controls.Add(content);
            Controls.Add(sidebar);

            ConfigureStudentPage();
            ConfigureTrainingPages();
            ConfigureStudyPages();
            ConfigurePasswordPage();
            WorkspacePageChanged(this, EventArgs.Empty);
            ResumeLayout(true);
        }

        private void HideTabHeader(object sender, EventArgs e)
        {
            // Clip the tiny native tab strip; navigation remains standard buttons.
            Region previous = tabs.Region;
            tabs.Region = new Region(new Rectangle(0, 6, tabs.Width, Math.Max(0, tabs.Height - 6)));
            previous?.Dispose();
        }

        private Button MenuButton(string text)
        {
            var button = new Button { Text = text };
            StyleMenuButton(button);
            return button;
        }

        private void StyleMenuButton(Button button)
        {
            button.Size = new Size(194, 48);
            button.Margin = new Padding(0, 4, 0, 4);
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(37, 79, 119);
            button.BackColor = AppTheme.Navy;
            button.ForeColor = Color.White;
            button.Font = new Font("Segoe UI", 12F);
            button.TextAlign = ContentAlignment.MiddleLeft;
            button.Padding = new Padding(12, 0, 0, 0);
            button.UseVisualStyleBackColor = false;
        }

        private void WorkspacePageChanged(object sender, EventArgs e)
        {
            int selected = tabs.SelectedIndex;
            if (selected < 0 || pageTitle == null) return;
            pageTitle.Text = pageNames[selected];
            pageDescription.Text = pageDescriptions[selected];
            for (int i = 0; i < navigation.Length; i++)
                navigation[i].BackColor = i == selected ? AppTheme.Blue : AppTheme.Navy;
        }

        private void OpenFeedbackClick(object sender, EventArgs e)
        {
            using (var feedback = new FeedbackForm(session, pageNames[tabs.SelectedIndex]))
                feedback.ShowDialog(this);
        }

        // Every page has the same structure: toolbar, full-width table, editor.
        private void ArrangePage(TabPage page, Control toolbar, DataGridView grid, Control editor)
        {
            page.Controls.Clear();
            var layout = AppTheme.Columns(1);
            layout.RowCount = 3;
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 66));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, editor.Height));
            AppTheme.Grid(grid);
            layout.Controls.Add(toolbar, 0, 0);
            layout.Controls.Add(grid, 0, 1);
            layout.Controls.Add(editor, 0, 2);
            page.Controls.Add(layout);
        }

        private Control Toolbar(TextBox search, Button find, Button export, Button create)
        {
            var row = AppTheme.Columns(4);
            row.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            row.ColumnStyles.Clear();
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            row.Controls.Add(AppTheme.Field("Tìm theo mã, họ tên hoặc số điện thoại", search), 0, 0);
            Button[] buttons = { find, export, create };
            for (int i = 0; i < buttons.Length; i++) {
                AppTheme.Button(buttons[i], i == 2);
                row.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, AppTheme.ButtonWidth(buttons[i]) + 12));
                buttons[i].Dock = DockStyle.Bottom;
                row.Controls.Add(buttons[i], i + 1, 0);
            }
            return row;
        }

        private Control Editor(string title, TableLayoutPanel fields, int rows, params Button[] actions)
        {
            var editor = AppTheme.Columns(1);
            editor.BackColor = Color.White;
            editor.Height = 40 + rows * 64 + 54;
            editor.RowCount = 3;
            editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            editor.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
            var heading = AppTheme.Label("   " + title, 13F, true);
            heading.BackColor = Color.FromArgb(230, 246, 246);
            editor.Controls.Add(heading, 0, 0);
            editor.Controls.Add(fields, 0, 1);
            editor.Controls.Add(AppTheme.Actions(actions), 0, 2);
            for (int i = 0; i < rows; i++) fields.RowStyles.Add(new RowStyle(SizeType.Percent, 100F / rows));
            return editor;
        }

        private Control SimpleToolbar(string text, params Button[] buttons)
        {
            var row = AppTheme.Columns(buttons.Length + 1);
            row.ColumnStyles.Clear();
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            row.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            var label = AppTheme.Label(text);
            label.ForeColor = AppTheme.Muted;
            row.Controls.Add(label, 0, 0);
            for (int i = 0; i < buttons.Length; i++) {
                Button button = buttons[i];
                AppTheme.Button(button, button == btnNewCourse || button == btnNewClass || button == btnExportReport);
                row.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, AppTheme.ButtonWidth(button) + 12));
                button.Dock = DockStyle.Fill;
                button.Margin = new Padding(6, 10, 6, 10);
                row.Controls.Add(button, i + 1, 0);
            }
            return row;
        }

        private void ConfigureStudentPage()
        {
            btnNewStudent.Text = "+ Thêm học viên";
            btnSaveStudent.Text = "Lưu thay đổi";
            AppTheme.Button(btnSaveStudent, true);
            AppTheme.Button(btnDeleteStudent, false, true);
            var fields = AppTheme.Columns(3);
            fields.Controls.Add(AppTheme.Field("Mã học viên", txtStudentCode), 0, 0);
            fields.Controls.Add(AppTheme.Field("Họ và tên", txtStudentName), 1, 0);
            fields.Controls.Add(AppTheme.Field("Ngày sinh", dtBirth), 2, 0);
            fields.Controls.Add(AppTheme.Field("Giới tính", cboGender), 0, 1);
            fields.Controls.Add(AppTheme.Field("Điện thoại", txtPhone), 1, 1);
            fields.Controls.Add(AppTheme.Field("Email", txtEmail), 2, 1);
            var address = AppTheme.Field("Địa chỉ", txtAddress);
            fields.Controls.Add(address, 0, 2);
            fields.SetColumnSpan(address, 2);
            fields.Controls.Add(AppTheme.Field("Trạng thái", chkStudentActive), 2, 2);
            ArrangePage(tabStudents, Toolbar(txtSearch, btnSearch, btnExportStudents, btnNewStudent), gridStudents,
                Editor("Thông tin học viên", fields, 3, btnSaveStudent, btnDeleteStudent));
            txtSearch.KeyDown += (sender, e) => {
                if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; btnSearch.PerformClick(); }
            };
        }

        private void ConfigureTrainingPages()
        {
            btnNewCourse.Text = "+ Thêm khóa học";
            btnNewClass.Text = "+ Mở lớp học";
            AppTheme.Button(btnSaveCourse, true);
            AppTheme.Button(btnSaveClass, true);
            AppTheme.Button(btnDeleteCourse, false, true);
            AppTheme.Button(btnDeleteClass, false, true);
            var course = AppTheme.Columns(3);
            course.Controls.Add(AppTheme.Field("Mã khóa học", txtCourseCode), 0, 0);
            course.Controls.Add(AppTheme.Field("Tên khóa học", txtCourseName), 1, 0);
            course.Controls.Add(AppTheme.Field("Thời lượng (giờ)", numHours), 2, 0);
            course.Controls.Add(AppTheme.Field("Học phí (đồng)", numFee), 0, 1);
            course.Controls.Add(AppTheme.Field("Trạng thái", chkCourseActive), 1, 1);
            ArrangePage(tabCourses, SimpleToolbar("Chọn một khóa để sửa thông tin.", btnNewCourse), gridCourses,
                Editor("Thông tin khóa học", course, 2, btnSaveCourse, btnDeleteCourse));
            var room = AppTheme.Columns(3);
            room.Controls.Add(AppTheme.Field("Mã lớp", txtClassCode), 0, 0);
            room.Controls.Add(AppTheme.Field("Khóa học", cboCourse), 1, 0);
            room.Controls.Add(AppTheme.Field("Sĩ số tối đa", numCapacity), 2, 0);
            room.Controls.Add(AppTheme.Field("Giảng viên", txtTeacher), 0, 1);
            room.Controls.Add(AppTheme.Field("Ngày bắt đầu", dtStart), 1, 1);
            room.Controls.Add(AppTheme.Field("Ngày kết thúc", dtEnd), 2, 1);
            room.Controls.Add(AppTheme.Field("Trạng thái lớp", cboClassStatus), 0, 2);
            ArrangePage(tabClasses, SimpleToolbar("Mỗi lớp thuộc một khóa học.", btnNewClass), gridClasses,
                Editor("Thông tin lớp học", room, 3, btnSaveClass, btnDeleteClass));
        }

        private Control FilterToolbar(string caption, ComboBox filter, Button action = null)
        {
            var row = AppTheme.Columns(2);
            row.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            row.ColumnStyles[0].Width = 65;
            row.ColumnStyles[1].Width = 35;
            row.Controls.Add(AppTheme.Field(caption, filter), 0, 0);
            if (action != null) {
                AppTheme.Button(action);
                action.Dock = DockStyle.Bottom;
                row.Controls.Add(action, 1, 0);
            }
            return row;
        }

        private void ConfigureStudyPages()
        {
            AppTheme.Button(btnEnroll, true);
            AppTheme.Button(btnEnrollmentStatus);
            var enroll = AppTheme.Columns(3);
            enroll.Controls.Add(AppTheme.Field("Học viên", cboStudent), 0, 0);
            enroll.Controls.Add(AppTheme.Field("Lớp học", cboEnrollClass), 1, 0);
            enroll.Controls.Add(AppTheme.Field("Trạng thái đăng ký đang chọn", cboEnrollmentStatus), 2, 0);
            ArrangePage(tabEnrollments, FilterToolbar("Lọc theo lớp", cboEnrollmentFilter), gridEnrollments,
                Editor("Đăng ký học • Học phí được giữ theo lúc ghi danh", enroll, 1, btnEnroll, btnEnrollmentStatus));
            AppTheme.Button(btnSaveResult, true);
            AppTheme.Button(btnDeleteResult, false, true);
            var result = AppTheme.Columns(3);
            lblSelectedResult.Dock = DockStyle.Fill;
            lblSelectedResult.ForeColor = AppTheme.Teal;
            result.Controls.Add(lblSelectedResult, 0, 0);
            result.SetColumnSpan(lblSelectedResult, 3);
            result.Controls.Add(AppTheme.Field("Điểm quá trình (40%)", numProgress), 0, 1);
            result.Controls.Add(AppTheme.Field("Điểm cuối kỳ (60%)", numFinal), 1, 1);
            result.Controls.Add(AppTheme.Field("Ghi chú", txtResultNote), 2, 1);
            ArrangePage(tabResults, FilterToolbar("Lớp cần xem kết quả", cboResultFilter, btnExportResults), gridResults,
                Editor("Nhập điểm từ 0–10 • Điểm TB từ 5: Đạt", result, 2, btnSaveResult, btnDeleteResult));
            AppTheme.Button(btnReport);
            AppTheme.Button(btnExportReport, true);
            lblSummary.Dock = DockStyle.Fill;
            lblSummary.ForeColor = AppTheme.Navy;
            lblSummary.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblSummary.BackColor = Color.FromArgb(226, 236, 249);
            lblSummary.Padding = new Padding(16, 4, 16, 4);
            var summary = AppTheme.Columns(1);
            summary.Height = 118;
            summary.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            summary.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            summary.Controls.Add(lblSummary, 0, 0);
            summary.Controls.Add(AppTheme.Label("Học phí đăng ký không đồng nghĩa với số tiền đã thu.", 10F), 0, 1);
            ArrangePage(tabReports, SimpleToolbar("Báo cáo theo lớp, không tính đăng ký đã hủy.", btnExportReport, btnReport), gridReport, summary);
        }

        private void ConfigurePasswordPage()
        {
            tabPassword.Controls.Clear();
            var fields = AppTheme.Columns(1);
            fields.Controls.Add(AppTheme.Field("Mật khẩu hiện tại", txtOldPassword), 0, 0);
            fields.Controls.Add(AppTheme.Field("Mật khẩu mới (8–100 ký tự)", txtNewPassword), 0, 1);
            fields.Controls.Add(AppTheme.Field("Nhập lại mật khẩu mới", txtConfirmPassword), 0, 2);
            AppTheme.Button(btnChangePassword, true);
            var editor = Editor("Bảo vệ tài khoản của bạn", fields, 3, btnChangePassword);
            editor.Dock = DockStyle.Top;
            var container = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12, 25, 12, 12), AutoScroll = true };
            container.Controls.Add(editor);
            tabPassword.Controls.Add(container);
        }
    }
}
