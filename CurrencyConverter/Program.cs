using System;
using System.Windows.Forms;
using CurrencyConverter.Forms;
using CurrencyConverter.Services;

namespace CurrencyConverter
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            while (true)
            {
                // 1) شاشة الدخول: إغلاقها دون نجاح ينهي البرنامج
                using (LoginForm login = new LoginForm())
                {
                    if (login.ShowDialog() != DialogResult.OK) return;
                }

                // 2) جلسة جديدة (أرشيف + مفضلة فارغة) لكل تسجيل دخول
                AppState state = new AppState();
                using (MainForm main = new MainForm(state))
                {
                    main.ShowDialog();
                    // إذا أُغلقت النافذة بدون "تسجيل الخروج" ينتهي البرنامج
                    if (!main.LoggedOut) return;
                }
            }
        }
    }
}
