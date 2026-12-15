using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using CurrencyConverter.Models;
using CurrencyConverter.Services;

namespace CurrencyConverter.Forms
{
    /// <summary>شاشة أسعار العملات: اختيار التاريخ، عرض الجدول، واستيراد ملفات JSON إضافية.</summary>
    public class RatesForm : BaseChildForm
    {
        private readonly ComboBox _cmbDates = new ComboBox();
        private readonly Button _btnImport;
        private readonly DataGridView _grid = new DataGridView();
        private readonly Label _lblInfo = new Label();
        private bool _loading;

        public RatesForm(AppState state, INavigator navigator) : base(state, navigator)
        {
            _cmbDates.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbDates.Width = 180;
            _cmbDates.Margin = new Padding(6);
            _cmbDates.FormattingEnabled = true;
            _cmbDates.FormatString = "yyyy-MM-dd";
            _cmbDates.SelectedIndexChanged += CmbDates_SelectedIndexChanged;

            _btnImport = UiHelper.CreateButton("استيراد JSON");
            _btnImport.Click += BtnImport_Click;

            UiHelper.StyleGrid(_grid);
            UiHelper.AddColumn(_grid, "colCode", "الرمز", "Code", null);
            UiHelper.AddColumn(_grid, "colName", "العملة", "Name", null);
            UiHelper.AddColumn(_grid, "colRate", "لكل دولار", "Rate", "F4");

            _lblInfo.Dock = DockStyle.Bottom;
            _lblInfo.Height = 36;
            _lblInfo.AutoSize = false;

            FlowLayoutPanel top = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 56,
                RightToLeft = RightToLeft.Yes,
                FlowDirection = FlowDirection.LeftToRight, // مع RTL يبدأ من اليمين
                WrapContents = false
            };
            top.Controls.Add(new Label { Text = "التاريخ", AutoSize = true, Margin = new Padding(6, 12, 6, 0) });
            top.Controls.Add(_cmbDates);
            top.Controls.Add(_btnImport);

            // ترتيب الإضافة: الجدول (Fill) أولاً ثم العناصر العلوية والسفلية
            Controls.Add(_grid);
            Controls.Add(_lblInfo);
            Controls.Add(top);
            Controls.Add(UiHelper.CreateTitle("أسعار العملات اليومية"));
        }

        public override void OnPageActivated()
        {
            RefreshDates(null);
        }

        private void RefreshDates(DateTime? keep)
        {
            _loading = true;
            // الأحدث أولاً في القائمة
            List<DateTime> dates = State.Archive.Dates.OrderByDescending(d => d).ToList();
            _cmbDates.DataSource = null;
            _cmbDates.DataSource = dates;
            if (dates.Count > 0)
            {
                _cmbDates.SelectedItem = (keep.HasValue && dates.Contains(keep.Value)) ? keep.Value : dates[0];
            }
            _loading = false;
            ShowSelectedDay();
        }

        private void CmbDates_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_loading) ShowSelectedDay();
        }

        private void ShowSelectedDay()
        {
            if (_cmbDates.SelectedItem == null)
            {
                _grid.DataSource = null;
                _lblInfo.Text = "لا توجد أسعار متاحة. استورد ملفات JSON أولاً.";
                return;
            }

            DateTime date = (DateTime)_cmbDates.SelectedItem;
            ExchangeRateDay day = State.Archive.Get(date);
            if (day == null)
            {
                _grid.DataSource = null;
                _lblInfo.Text = "لا توجد أسعار لهذا التاريخ.";
                return;
            }

            List<RateRow> rows = day.Rates
                .OrderBy(r => r.Key != "USD")
                .ThenBy(r => r.Key)
                .Select(r => new RateRow(r.Key, CurrencyNames.Get(r.Key), r.Value))
                .ToList();

            _grid.DataSource = rows;
            _lblInfo.Text = "عدد العملات: " + day.Count + "     |     تاريخ البيانات: " + day.Date.ToString("yyyy-MM-dd");
        }

        private void BtnImport_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "اختر ملفات الأسعار";
                dialog.Filter = "ملفات JSON (*.json)|*.json";
                dialog.Multiselect = true;
                if (dialog.ShowDialog() != DialogResult.OK) return;

                ImportResult result = State.Archive.LoadFiles(dialog.FileNames, State.Parser);

                DateTime? keep = _cmbDates.SelectedItem == null ? (DateTime?)null : (DateTime)_cmbDates.SelectedItem;
                RefreshDates(keep);

                string message = "تم استيراد " + result.Loaded + " ملف بنجاح.";
                if (result.HasErrors)
                {
                    message += "\nتعذر استيراد " + result.Errors.Count + " ملف:\n" + string.Join("\n", result.Errors);
                    UiHelper.ShowMessage(message, MessageBoxIcon.Warning);
                }
                else
                {
                    ShowInfo(message);
                }
            }
        }
    }
}
