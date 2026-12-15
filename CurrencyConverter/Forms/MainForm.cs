using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using CurrencyConverter.Services;

namespace CurrencyConverter.Forms
{
    /// <summary>
    /// النافذة الرئيسية: قائمة جانبية يمينية قابلة للطي + منطقة محتوى تعرض النوافذ الفرعية.
    /// تطبّق INavigator ليتمكن الأبناء من طلب فتح شاشة التحويل.
    /// </summary>
    public class MainForm : Form, INavigator
    {
        private const int MenuWidthExpanded = 210;
        private const int MenuWidthCollapsed = 56;

        private readonly AppState _state;
        private readonly Panel _menu = new Panel();
        private readonly Panel _content = new Panel();
        private readonly List<Button> _menuButtons = new List<Button>();

        private Button _btnToggle, _btnHome, _btnRates, _btnConvert, _btnFavorites, _btnHistory, _btnLogout;
        private BaseChildForm _current;
        private bool _collapsed;

        public bool LoggedOut { get; private set; }

        public MainForm(AppState state)
        {
            _state = state;

            Text = "Currency Converter Application";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            Font = UiHelper.BaseFont;
            ClientSize = new Size(1000, 650);
            MinimumSize = new Size(850, 600);
            StartPosition = FormStartPosition.CenterScreen;

            _content.Dock = DockStyle.Fill;
            _content.BackColor = Color.White;

            _menu.Dock = DockStyle.Right; // مع RightToLeft تظهر القائمة على اليمين
            _menu.Width = MenuWidthExpanded;
            _menu.BackColor = UiHelper.Dark;

            BuildMenu();

            // الأهم: عنصر الـ Fill يُضاف أولاً، ثم القائمة
            Controls.Add(_content);
            Controls.Add(_menu);

            Shown += MainForm_Shown;
        }

        private void BuildMenu()
        {
            _btnToggle = CreateMenuButton("القائمة");
            _btnHome = CreateMenuButton("الرئيسية");
            _btnRates = CreateMenuButton("أسعار العملات");
            _btnConvert = CreateMenuButton("تحويل العملات");
            _btnFavorites = CreateMenuButton("المفضلة");
            _btnHistory = CreateMenuButton("التحليل التاريخي");
            _btnLogout = CreateMenuButton("تسجيل الخروج");

            _btnToggle.Click += delegate { ToggleMenu(); };
            _btnHome.Click += delegate { ShowPage(new HomeForm(_state, this), _btnHome); };
            _btnRates.Click += delegate { ShowPage(new RatesForm(_state, this), _btnRates); };
            _btnConvert.Click += delegate { ShowConvert(null, null); };
            _btnFavorites.Click += delegate { ShowPage(new FavoritesForm(_state, this), _btnFavorites); };
            _btnHistory.Click += delegate { ShowPage(new HistoryForm(_state, this), _btnHistory); };
            _btnLogout.Click += BtnLogout_Click;

            // العنصر الأخير إضافةً يظهر في الأعلى (Dock = Top)، لذلك نضيف بترتيب معكوس.
            Button[] ordered = { _btnToggle, _btnHome, _btnRates, _btnConvert, _btnFavorites, _btnHistory, _btnLogout };
            _menuButtons.AddRange(ordered);
            for (int i = ordered.Length - 1; i >= 0; i--)
                _menu.Controls.Add(ordered[i]);
        }

        private static Button CreateMenuButton(string text)
        {
            Button b = new Button
            {
                Text = text,
                Dock = DockStyle.Top,
                Height = 52,
                FlatStyle = FlatStyle.Flat,
                BackColor = UiHelper.Dark,
                ForeColor = Color.White,
                Cursor = Cursors.Hand,
                TextAlign = ContentAlignment.MiddleCenter
            };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        private void MainForm_Shown(object sender, EventArgs e)
        {
            ImportResult startup = _state.StartupResult;
            if (startup.HasErrors)
            {
                UiHelper.ShowMessage("تعذر تحميل بعض الملفات عند بدء التشغيل:\n" + string.Join("\n", startup.Errors),
                    MessageBoxIcon.Warning);
            }
            ShowPage(new HomeForm(_state, this), _btnHome);
        }

        private void ToggleMenu()
        {
            _collapsed = !_collapsed;
            _menu.Width = _collapsed ? MenuWidthCollapsed : MenuWidthExpanded;
            _btnToggle.Text = _collapsed ? "☰" : "القائمة";
            foreach (Button b in _menuButtons)
            {
                if (b != _btnToggle) b.Visible = !_collapsed;
            }
        }

        private void ShowPage(BaseChildForm page, Button active)
        {
            _content.SuspendLayout();
            if (_current != null)
            {
                _content.Controls.Remove(_current);
                _current.Dispose();
            }
            _current = page;
            _content.Controls.Add(page);
            page.Show();
            page.OnPageActivated(); // تعدد الأشكال: كل شاشة تحدّث نفسها بطريقتها
            _content.ResumeLayout();

            foreach (Button b in _menuButtons)
                b.BackColor = (b == active) ? UiHelper.Selected : UiHelper.Dark;
        }

        public void ShowConvert(string from, string to)
        {
            ConvertForm page = new ConvertForm(_state, this);
            ShowPage(page, _btnConvert);
            if (from != null && to != null) page.SetPair(from, to);
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            _state.Favorites.Clear();
            LoggedOut = true;
            Close();
        }
    }
}
