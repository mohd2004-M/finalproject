using System;
using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverter.Forms
{
    /// <summary>شاشة تسجيل الدخول (Admin / 123).</summary>
    public class LoginForm : Form
    {
        private const string ValidUser = "Admin";
        private const string ValidPassword = "123";

        private readonly TextBox _txtUser = new TextBox();
        private readonly TextBox _txtPassword = new TextBox();
        private readonly Button _btnLogin;

        public LoginForm()
        {
            Text = "Currency Converter Application";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            Font = UiHelper.BaseFont;
            ClientSize = new Size(560, 360);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = UiHelper.Light;

            Label title = UiHelper.CreateTitle("نظام تحويل العملات");
            title.Height = 80;

            _txtUser.Text = "Admin";
            _txtUser.Dock = DockStyle.Fill;
            _txtPassword.UseSystemPasswordChar = true; // إخفاء الأحرف أثناء الكتابة
            _txtPassword.Dock = DockStyle.Fill;

            _btnLogin = UiHelper.CreateButton("تسجيل الدخول");
            _btnLogin.Dock = DockStyle.Fill;
            _btnLogin.Click += BtnLogin_Click;

            TableLayoutPanel table = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 3,
                Padding = new Padding(40, 10, 40, 30),
                BackColor = Color.White
            };
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35f));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65f));
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 50f));
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 50f));
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 60f));

            table.Controls.Add(new Label { Text = "اسم المستخدم", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleRight }, 0, 0);
            table.Controls.Add(_txtUser, 1, 0);
            table.Controls.Add(new Label { Text = "كلمة المرور", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleRight }, 0, 1);
            table.Controls.Add(_txtPassword, 1, 1);
            table.Controls.Add(_btnLogin, 0, 2);
            table.SetColumnSpan(_btnLogin, 2);

            Controls.Add(table);
            Controls.Add(title);

            AcceptButton = _btnLogin;
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string user = _txtUser.Text.Trim();
            string password = _txtPassword.Text;

            if (user == ValidUser && password == ValidPassword)
            {
                DialogResult = DialogResult.OK; // يغلق النافذة وينتقل البرنامج للشاشة الرئيسية
                return;
            }

            UiHelper.ShowMessage("اسم المستخدم أو كلمة المرور غير صحيحة.", MessageBoxIcon.Error);
            _txtPassword.Clear(); // مسح كلمة المرور عند الفشل
            _txtPassword.Focus();
        }
    }
}
