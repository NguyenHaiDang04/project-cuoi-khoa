using System.Drawing;
using System.Windows.Forms;

namespace NovaCenter.GUI
{
    partial class LoginForm
    {
        private Label title, lblStatus;
        private PictureBox brandLogo;
        private TextBox txtUsername, txtPassword;
        private CheckBox chkShowPassword;
        private Button btnLogin, btnRetry, btnExit;
        private ErrorProvider errors;

        protected override void Dispose(bool disposing)
        {
            if (disposing) errors?.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            SuspendLayout();
            Font = new Font("Segoe UI", 11F);
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(560, 620);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = AppTheme.Background;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "NOVA — Đăng nhập";
            errors = new ErrorProvider { ContainerControl = this, BlinkStyle = ErrorBlinkStyle.NeverBlink };
            var header = new Panel { Dock = DockStyle.Top, Height = 126, BackColor = AppTheme.Navy };
            brandLogo = new PictureBox {
                Name = "brandLogo", Location = new Point(36, 28), Size = new Size(70, 70),
                SizeMode = PictureBoxSizeMode.Zoom, TabStop = false, AccessibleName = "Logo NOVA"
            };
            title = new Label {
                Text = "NOVA", Font = new Font("Segoe UI", 26F, FontStyle.Bold), ForeColor = Color.White,
                Location = new Point(125, 22), Size = new Size(370, 52)
            };
            var subtitle = new Label {
                Text = "Trung tâm tin học • Quản lý học viên", ForeColor = Color.FromArgb(199, 222, 244),
                Location = new Point(130, 78), Size = new Size(390, 30), Font = new Font("Segoe UI", 10F)
            };
            header.Controls.AddRange(new Control[] { brandLogo, title, subtitle });
            txtUsername = new TextBox { Name = "txtUsername", MaxLength = 50, TabIndex = 0 };
            txtPassword = new TextBox { Name = "txtPassword", MaxLength = 100, UseSystemPasswordChar = true, TabIndex = 1 };
            chkShowPassword = new CheckBox {
                Name = "chkShowPassword", Text = "Hiện mật khẩu", Dock = DockStyle.Fill, TabIndex = 2
            };
            chkShowPassword.CheckedChanged += ShowPasswordChanged;
            btnLogin = new Button { Name = "btnLogin", Text = "Đăng nhập", Enabled = false, Dock = DockStyle.Fill, TabIndex = 3 };
            btnExit = new Button { Name = "btnExit", Text = "Thoát", Dock = DockStyle.Fill, TabIndex = 4 };
            btnRetry = new Button { Name = "btnRetry", Text = "Kết nối lại", Dock = DockStyle.Fill, Visible = false, TabIndex = 5 };
            AppTheme.Button(btnLogin, true);
            AppTheme.Button(btnExit);
            AppTheme.Button(btnRetry);
            btnLogin.Click += LoginClick;
            btnRetry.Click += RetryClick;
            btnExit.Click += (sender, e) => Close();
            AcceptButton = btnLogin;
            CancelButton = btnExit;
            lblStatus = new Label {
                Name = "lblStatus", Text = "Đang kết nối SQL Server...", Dock = DockStyle.Bottom,
                Height = 80, Padding = new Padding(24, 10, 24, 10), TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.FromArgb(229, 243, 241), ForeColor = AppTheme.Teal
            };
            var fields = AppTheme.Columns(1);
            fields.Padding = new Padding(24, 14, 24, 12);
            fields.RowCount = 7;
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 76));
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 76));
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            fields.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            fields.Controls.Add(AppTheme.Label("Đăng nhập vào hệ thống", 17F, true), 0, 0);
            fields.Controls.Add(AppTheme.Field("Tên đăng nhập", txtUsername), 0, 1);
            fields.Controls.Add(AppTheme.Field("Mật khẩu", txtPassword), 0, 2);
            fields.Controls.Add(chkShowPassword, 0, 3);
            var buttons = AppTheme.Columns(2);
            buttons.Controls.Add(btnLogin, 0, 0);
            buttons.Controls.Add(btnExit, 1, 0);
            fields.Controls.Add(buttons, 0, 4);
            fields.Controls.Add(btnRetry, 0, 5);
            var hint = AppTheme.Label("Sử dụng tài khoản do trung tâm cấp.", 10F);
            hint.ForeColor = AppTheme.Muted;
            fields.Controls.Add(hint, 0, 6);
            Controls.Add(fields);
            Controls.Add(header);
            Controls.Add(lblStatus);
            Shown += FormShown;
            ResumeLayout(true);
        }
    }
}
