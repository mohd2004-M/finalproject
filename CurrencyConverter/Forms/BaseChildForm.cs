using System.Windows.Forms;
using CurrencyConverter.Services;

namespace CurrencyConverter.Forms
{
    /// <summary>
    /// الصنف الأب لكل الشاشات الفرعية (الوراثة).
    /// يضبط الإعدادات المشتركة: عرض داخل Panel، اتجاه RTL، الخط.
    /// وكل شاشة تعيد تعريف OnPageActivated بطريقتها (تعدد الأشكال).
    /// </summary>
    public abstract class BaseChildForm : Form
    {
        protected AppState State { get; }
        protected INavigator Navigator { get; }

        protected BaseChildForm(AppState state, INavigator navigator)
        {
            State = state;
            Navigator = navigator;

            TopLevel = false;
            FormBorderStyle = FormBorderStyle.None;
            Dock = DockStyle.Fill;
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            Font = UiHelper.BaseFont;
            BackColor = System.Drawing.Color.White;
            Padding = new Padding(20);
        }

        /// <summary>تُستدعى كلما ظهرت الشاشة داخل النافذة الرئيسية لتحديث محتواها.</summary>
        public abstract void OnPageActivated();

        protected void ShowError(string text)
        {
            UiHelper.ShowMessage(text, MessageBoxIcon.Error);
        }

        protected void ShowInfo(string text)
        {
            UiHelper.ShowMessage(text, MessageBoxIcon.Information);
        }
    }
}
