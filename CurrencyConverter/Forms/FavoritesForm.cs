using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using CurrencyConverter.Models;
using CurrencyConverter.Services;

namespace CurrencyConverter.Forms
{
    /// <summary>شاشة التحويلات المفضلة (مؤقتة في الذاكرة).</summary>
    public class FavoritesForm : BaseChildForm
    {
        private readonly DataGridView _grid = new DataGridView();
        private readonly Button _btnUse;
        private readonly Button _btnDelete;

        public FavoritesForm(AppState state, INavigator navigator) : base(state, navigator)
        {
            UiHelper.StyleGrid(_grid);
            UiHelper.AddColumn(_grid, "colFrom", "من عملة", "From", null);
            UiHelper.AddColumn(_grid, "colTo", "إلى عملة", "To", null);
            _grid.CellDoubleClick += Grid_CellDoubleClick;

            _btnUse = UiHelper.CreateButton("استخدام الزوج");
            _btnDelete = UiHelper.CreateButton("حذف المحدد");
            _btnUse.Click += delegate { UseSelectedPair(); };
            _btnDelete.Click += BtnDelete_Click;

            FlowLayoutPanel top = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 56,
                RightToLeft = RightToLeft.Yes,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false
            };
            top.Controls.Add(_btnUse);
            top.Controls.Add(_btnDelete);

            Label hint = new Label
            {
                Text = "انقر نقراً مزدوجاً على الصف لاستخدام الزوج",
                Dock = DockStyle.Bottom,
                Height = 40,
                AutoSize = false
            };

            Controls.Add(_grid);
            Controls.Add(hint);
            Controls.Add(top);
            Controls.Add(UiHelper.CreateTitle("التحويلات المفضلة"));
        }

        public override void OnPageActivated()
        {
            Reload();
        }

        private void Reload()
        {
            _grid.DataSource = new BindingList<FavoriteRow>(
                State.Favorites.Items.Select(t => new FavoriteRow(t.Item1, t.Item2)).ToList());
        }

        private void Grid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // تجاهل النقر على رؤوس الأعمدة
            UseSelectedPair();
        }

        private void UseSelectedPair()
        {
            if (_grid.CurrentRow == null)
            {
                ShowInfo("اختر زوجاً من الجدول أولاً.");
                return;
            }

            FavoriteRow row = _grid.CurrentRow.DataBoundItem as FavoriteRow;
            if (row == null) return;

            string from = row.From, to = row.To;
            // التنفيذ بعد انتهاء الحدث الحالي لأن التنقل سيتخلص من هذه الشاشة
            BeginInvoke(new Action(() => Navigator.ShowConvert(from, to)));
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (_grid.CurrentRow == null)
            {
                ShowInfo("اختر زوجاً من الجدول أولاً.");
                return;
            }
            State.Favorites.RemoveAt(_grid.CurrentRow.Index);
            Reload();
        }
    }
}
