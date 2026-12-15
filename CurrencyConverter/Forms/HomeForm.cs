using System.Drawing;
using System.Windows.Forms;
using CurrencyConverter.Services;

namespace CurrencyConverter.Forms
{
    /// <summary>الصفحة الرئيسية الترحيبية.</summary>
    public class HomeForm : BaseChildForm
    {
        public HomeForm(AppState state, INavigator navigator) : base(state, navigator)
        {
            // الضم (Dock) يبدأ من آخر عنصر مضاف، لذلك نضيف من الأسفل إلى الأعلى.
            Controls.Add(MakeLine("اختر إحدى الوظائف من القائمة الجانبية", 12f, 40));
            Controls.Add(MakeLine("إدارة أسعار الصرف وتحويل العملات وتحليلها تاريخياً", 12f, 40));
            Controls.Add(MakeLine("مرحباً بك في نظام تحويل العملات", 14f, 50));
            Controls.Add(UiHelper.CreateTitle("نظام تحويل العملات"));
        }

        private static Label MakeLine(string text, float size, int height)
        {
            return new Label
            {
                Text = text,
                Font = new Font("Segoe UI", size),
                Dock = DockStyle.Top,
                Height = height,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter
            };
        }

        public override void OnPageActivated()
        {
            // لا يوجد ما يُحدّث في الصفحة الترحيبية.
        }
    }
}
