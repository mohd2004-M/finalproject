using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace CurrencyConverter.Forms
{
    /// <summary>أدوات مساعدة لتوحيد شكل الواجهات (ألوان، أزرار، جداول، رسائل RTL).</summary>
    internal static class UiHelper
    {
        public static readonly Color Dark = Color.FromArgb(24, 54, 92);
        public static readonly Color Primary = Color.FromArgb(36, 104, 160);
        public static readonly Color Selected = Color.FromArgb(52, 120, 190);
        public static readonly Color Light = Color.FromArgb(245, 247, 250);

        public static readonly Font BaseFont = new Font("Segoe UI", 10f);
        public static readonly Font TitleFont = new Font("Segoe UI", 18f);

        public static Label CreateTitle(string text)
        {
            return new Label
            {
                Text = text,
                Font = TitleFont,
                ForeColor = Dark,
                Dock = DockStyle.Top,
                Height = 60,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter
            };
        }

        public static Button CreateButton(string text)
        {
            Button b = new Button
            {
                Text = text,
                BackColor = Primary,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Height = 38,
                MinimumSize = new Size(120, 38),
                AutoSize = true,
                Cursor = Cursors.Hand,
                Margin = new Padding(6)
            };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        public static void StyleGrid(DataGridView grid)
        {
            grid.Dock = DockStyle.Fill;
            grid.RightToLeft = RightToLeft.Yes;
            grid.AutoGenerateColumns = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.AllowUserToOrderColumns = false;
            grid.ReadOnly = true;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.RowHeadersVisible = false;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = 38;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Dark;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(214, 230, 247);
            grid.DefaultCellStyle.SelectionForeColor = Color.Black;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Light;
            grid.RowTemplate.Height = 32;
        }

        public static void AddColumn(DataGridView grid, string name, string header, string property, string format)
        {
            DataGridViewTextBoxColumn col = new DataGridViewTextBoxColumn
            {
                Name = name,
                HeaderText = header,
                DataPropertyName = property,
                SortMode = DataGridViewColumnSortMode.NotSortable
            };
            if (format != null)
            {
                col.DefaultCellStyle.Format = format;
                col.DefaultCellStyle.FormatProvider = CultureInfo.InvariantCulture;
            }
            grid.Columns.Add(col);
        }

        public static void ShowMessage(string text, MessageBoxIcon icon)
        {
            string caption = icon == MessageBoxIcon.Error ? "خطأ" : (icon == MessageBoxIcon.Warning ? "تنبيه" : "معلومة");
            MessageBox.Show(text, caption, MessageBoxButtons.OK, icon,
                MessageBoxDefaultButton.Button1,
                MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
        }
    }
}
