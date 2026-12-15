using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using CurrencyConverter.Models;
using CurrencyConverter.Services;

namespace CurrencyConverter.Forms
{
    /// <summary>
    /// شاشة تحويل العملات بأحدث الأسعار.
    /// ملاحظة: الحساب نفسه في ConversionService، وهذا الصنف يتعامل مع الواجهة فقط.
    /// </summary>
    public class ConvertForm : BaseChildForm
    {
        private readonly ComboBox _cmbFrom = new ComboBox();
        private readonly ComboBox _cmbTo = new ComboBox();
        private readonly TextBox _txtAmount = new TextBox();
        private readonly TextBox _txtResult = new TextBox();
        private readonly Button _btnSwap;
        private readonly Button _btnConvert;
        private readonly Button _btnFavorite;
        private readonly Label _lblDate = new Label();
        private readonly Label _lblRate = new Label();
        private readonly ErrorProvider _errors = new ErrorProvider();

        private ExchangeRateDay _day;
        private bool _loading;

        public ConvertForm(AppState state, INavigator navigator) : base(state, navigator)
        {
            _cmbFrom.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbTo.DropDownStyle = ComboBoxStyle.DropDownList;
            _txtResult.ReadOnly = true;
            _errors.BlinkStyle = ErrorBlinkStyle.NeverBlink;

            _lblDate.Dock = DockStyle.Top;
            _lblDate.Height = 32;
            _lblDate.AutoSize = false;
            _lblDate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            _lblRate.Dock = DockStyle.Top;
            _lblRate.Height = 36;
            _lblRate.AutoSize = false;
            _lblRate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            _btnSwap = UiHelper.CreateButton("تبديل العملات");
            _btnConvert = UiHelper.CreateButton("تحويل");
            _btnFavorite = UiHelper.CreateButton("إضافة للمفضلة");

            _cmbFrom.SelectedIndexChanged += delegate { Recalculate(false); };
            _cmbTo.SelectedIndexChanged += delegate { Recalculate(false); };
            _txtAmount.TextChanged += delegate { Recalculate(false); };
            _btnSwap.Click += BtnSwap_Click;
            _btnConvert.Click += delegate { Recalculate(true); };
            _btnFavorite.Click += BtnFavorite_Click;

            TableLayoutPanel table = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                ColumnCount = 2
            };
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130f));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            AddRow(table, "من عملة", _cmbFrom);
            AddRow(table, "المبلغ", _txtAmount);
            AddRow(table, "", _btnSwap);
            AddRow(table, "إلى عملة", _cmbTo);
            AddRow(table, "المبلغ بعد التحويل", _txtResult);

            FlowLayoutPanel buttons = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 56,
                RightToLeft = RightToLeft.Yes,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false
            };
            buttons.Controls.Add(_btnConvert);
            buttons.Controls.Add(_btnFavorite);

            // الأخير إضافةً هو الأعلى موضعاً
            Controls.Add(_lblRate);
            Controls.Add(buttons);
            Controls.Add(table);
            Controls.Add(_lblDate);
            Controls.Add(UiHelper.CreateTitle("تحويل العملات"));
        }

        private static void AddRow(TableLayoutPanel table, string label, Control control)
        {
            int row = table.RowCount;
            table.RowCount = row + 1;
            table.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            control.Dock = DockStyle.Fill;
            control.Margin = new Padding(6);
            table.Controls.Add(new Label { Text = label, AutoSize = true, Anchor = AnchorStyles.Right, Margin = new Padding(6, 10, 6, 6) }, 0, row);
            table.Controls.Add(control, 1, row);
        }

        public override void OnPageActivated()
        {
            _day = State.Archive.Latest;
            if (_day == null)
            {
                _lblDate.Text = "لا توجد أسعار متاحة. استورد ملفات الأسعار أولاً.";
                _lblRate.Text = "";
                Enabled = false;
                return;
            }

            Enabled = true;
            _loading = true;

            string[] codes = _day.Rates.Keys.OrderBy(c => c != "USD").ThenBy(c => c).ToArray();
            _cmbFrom.Items.Clear();
            _cmbTo.Items.Clear();
            _cmbFrom.Items.AddRange(codes);
            _cmbTo.Items.AddRange(codes);

            _cmbFrom.SelectedItem = codes.Contains("USD") ? "USD" : codes[0];
            _cmbTo.SelectedItem = codes.Contains("ILS") ? "ILS" : codes[codes.Length > 1 ? 1 : 0];
            _txtAmount.Text = "100";
            _lblDate.Text = "أحدث تاريخ للأسعار: " + _day.Date.ToString("yyyy-MM-dd");

            _loading = false;
            Recalculate(false);
        }

        /// <summary>تحديد العملتين مسبقاً (تُستدعى من شاشة المفضلة).</summary>
        public void SetPair(string from, string to)
        {
            if (_day == null) return;
            _loading = true;
            if (_cmbFrom.Items.Contains(from)) _cmbFrom.SelectedItem = from;
            if (_cmbTo.Items.Contains(to)) _cmbTo.SelectedItem = to;
            _loading = false;
            Recalculate(false);
        }

        private void BtnSwap_Click(object sender, EventArgs e)
        {
            object from = _cmbFrom.SelectedItem;
            object to = _cmbTo.SelectedItem;
            _loading = true;
            _cmbFrom.SelectedItem = to;
            _cmbTo.SelectedItem = from;
            _loading = false;
            Recalculate(false);
        }

        private void BtnFavorite_Click(object sender, EventArgs e)
        {
            string from = _cmbFrom.SelectedItem as string;
            string to = _cmbTo.SelectedItem as string;
            if (from == null || to == null) return;

            if (State.Favorites.Add(from, to))
                ShowInfo("تمت إضافة الزوج " + from + " ← " + to + " إلى المفضلة.");
            else
                ShowInfo("هذا الزوج موجود مسبقاً في المفضلة.");
        }

        private void Recalculate(bool showErrors)
        {
            if (_loading || _day == null) return;

            string from = _cmbFrom.SelectedItem as string;
            string to = _cmbTo.SelectedItem as string;
            if (from == null || to == null) return;

            // التحقق من المبلغ
            string text = _txtAmount.Text.Trim();
            decimal amount;
            string error = null;
            if (text.Length == 0)
                error = "أدخل المبلغ.";
            else if (!TryParseAmount(text, out amount))
                error = "المبلغ يجب أن يكون رقماً صحيحاً أو عشرياً.";
            else if (amount < 0m)
                error = "المبلغ يجب ألا يكون سالباً.";

            if (error != null)
            {
                _errors.SetError(_txtAmount, text.Length == 0 ? "" : error);
                _txtResult.Text = "";
                _lblRate.Text = "";
                if (showErrors) ShowError(error);
                return;
            }

            _errors.SetError(_txtAmount, "");
            TryParseAmount(text, out amount);

            try
            {
                decimal result = State.Converter.ConvertAmount(amount, from, to, _day);
                decimal unit = State.Converter.GetUnitRate(from, to, _day);
                _txtResult.Text = result.ToString("F4", CultureInfo.InvariantCulture) + " " + to;
                _lblRate.Text = "1 " + from + " = " + unit.ToString("F6", CultureInfo.InvariantCulture) + " " + to;
            }
            catch (ArgumentException ex)
            {
                _txtResult.Text = "";
                if (showErrors) ShowError(ex.Message);
            }
        }

        private static bool TryParseAmount(string text, out decimal value)
        {
            const NumberStyles style = NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign;
            return decimal.TryParse(text, style, CultureInfo.InvariantCulture, out value)
                || decimal.TryParse(text, style, CultureInfo.CurrentCulture, out value);
        }
    }
}
