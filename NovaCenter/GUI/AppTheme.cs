using System;
using System.Drawing;
using System.Windows.Forms;

namespace NovaCenter.GUI
{
    // Standard WinForms controls only: colors and spacing are defined once here.
    internal static class AppTheme
    {
        public static readonly Color Navy = Color.FromArgb(21, 55, 88);
        public static readonly Color Blue = Color.FromArgb(0, 105, 230);
        public static readonly Color Teal = Color.FromArgb(0, 132, 145);
        public static readonly Color Background = Color.FromArgb(240, 245, 251);
        public static readonly Color Ink = Color.FromArgb(20, 40, 65);
        public static readonly Color Muted = Color.FromArgb(87, 103, 121);
        public static readonly Color Line = Color.FromArgb(209, 221, 234);

        public static void Button(Button button, bool primary = false, bool danger = false)
        {
            button.AutoSize = false;
            button.Height = 42;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = primary ? 0 : 1;
            button.FlatAppearance.BorderColor = danger ? Color.Firebrick : Line;
            button.BackColor = primary ? Blue : Color.White;
            button.ForeColor = primary ? Color.White : danger ? Color.Firebrick : Ink;
            button.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            button.UseVisualStyleBackColor = false;
            button.Margin = new Padding(6);
        }

        public static Label Label(string text, float size = 10.5F, bool bold = false)
        {
            return new Label {
                Text = text, ForeColor = Ink, Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular),
                TextAlign = ContentAlignment.MiddleLeft, AutoEllipsis = true
            };
        }

        public static int ButtonWidth(Button button)
        {
            // Include room for text, borders and spacing instead of guessing a width.
            int textWidth = TextRenderer.MeasureText(button.Text, button.Font,
                Size.Empty, TextFormatFlags.SingleLine | TextFormatFlags.NoPadding).Width;
            return Math.Max(150, textWidth + 32);
        }

        public static TableLayoutPanel Columns(int count)
        {
            var table = new TableLayoutPanel {
                Dock = DockStyle.Fill, ColumnCount = count, Margin = Padding.Empty,
                Padding = Padding.Empty, BackColor = Color.Transparent
            };
            for (int i = 0; i < count; i++)
                table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / count));
            return table;
        }

        public static Panel Field(string caption, Control input)
        {
            var field = new Panel { Dock = DockStyle.Fill, Margin = new Padding(10, 2, 10, 2) };
            var label = Label(caption, 10.5F, true);
            label.Dock = DockStyle.Top;
            label.Height = 27;
            input.Dock = DockStyle.Top;
            input.Font = new Font("Segoe UI", 12F);
            input.Height = 34;
            input.Margin = Padding.Empty;
            field.Controls.Add(input);
            field.Controls.Add(label);
            return field;
        }

        public static FlowLayoutPanel Actions(params Button[] buttons)
        {
            var flow = new FlowLayoutPanel {
                Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false, Padding = Padding.Empty, Margin = Padding.Empty
            };
            foreach (Button button in buttons) {
                button.Width = ButtonWidth(button);
                flow.Controls.Add(button);
            }
            return flow;
        }

        public static void Grid(DataGridView grid)
        {
            grid.Dock = DockStyle.Fill;
            grid.Margin = new Padding(0, 8, 0, 12);
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.GridColor = Line;
            grid.RowHeadersVisible = false;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersHeight = 44;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(226, 236, 249);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Ink;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(226, 236, 249);
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 11.5F);
            grid.DefaultCellStyle.ForeColor = Ink;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(212, 232, 255);
            grid.DefaultCellStyle.SelectionForeColor = Ink;
            grid.DefaultCellStyle.Padding = new Padding(5, 2, 5, 2);
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 251, 255);
            grid.RowTemplate.Height = 40;
        }
    }
}
