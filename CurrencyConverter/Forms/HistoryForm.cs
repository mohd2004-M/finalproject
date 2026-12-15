using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using CurrencyConverter.Models;
using CurrencyConverter.Services;
using Label = System.Windows.Forms.Label; // تفادي التعارض مع Charting.Label

namespace CurrencyConverter.Forms
{
    /// <summary>شاشة التحليل التاريخي: رسم تغير سعر الدولار مقابل عملة خلال فترة.</summary>
    public class HistoryForm : BaseChildForm
    {
        private readonly DateTimePicker _dtFrom = new DateTimePicker();
        private readonly DateTimePicker _dtTo = new DateTimePicker();
        private readonly ComboBox _cmbCurrency = new ComboBox();
        private readonly Button _btnShow;
        private readonly Chart _chart = new Chart();
        private readonly Label _lblStats = new Label();

        public HistoryForm(AppState state, INavigator navigator) : base(state, navigator)
        {
            foreach (DateTimePicker picker in new[] { _dtFrom, _dtTo })
            {
                picker.Format = DateTimePickerFormat.Custom;
                picker.CustomFormat = "yyyy-MM-dd";
                picker.Width = 140;
                picker.Margin = new Padding(6);
                picker.RightToLeftLayout = true;
            }

            _cmbCurrency.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbCurrency.Width = 100;
            _cmbCurrency.Margin = new Padding(6);

            _btnShow = UiHelper.CreateButton("عرض الرسم");
            _btnShow.Click += delegate { ShowChart(true); };

            SetupChart();

            _lblStats.Dock = DockStyle.Bottom;
            _lblStats.Height = 40;
            _lblStats.AutoSize = false;
            _lblStats.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            FlowLayoutPanel row1 = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 50,
                RightToLeft = RightToLeft.Yes,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false
            };
            row1.Controls.Add(new Label { Text = "من تاريخ", AutoSize = true, Margin = new Padding(6, 10, 6, 0) });
            row1.Controls.Add(_dtFrom);
            row1.Controls.Add(new Label { Text = "إلى تاريخ", AutoSize = true, Margin = new Padding(20, 10, 6, 0) });
            row1.Controls.Add(_dtTo);
            row1.Controls.Add(new Label { Text = "العملة", AutoSize = true, Margin = new Padding(20, 10, 6, 0) });
            row1.Controls.Add(_cmbCurrency);
            row1.Controls.Add(_btnShow);

            Controls.Add(_chart);
            Controls.Add(_lblStats);
            Controls.Add(row1);
            Controls.Add(UiHelper.CreateTitle("التحليل التاريخي مقابل الدولار"));
        }

        private void SetupChart()
        {
            _chart.Dock = DockStyle.Fill;
            _chart.RightToLeft = RightToLeft.No; // الرسم بالاتجاه المعتاد (يسار → يمين)

            ChartArea area = new ChartArea("main");
            area.AxisX.Title = "التاريخ";
            area.AxisY.Title = "عدد الوحدات لكل دولار";
            area.AxisX.LabelStyle.Format = "dd-MM";
            area.AxisX.MajorGrid.LineColor = System.Drawing.Color.Gainsboro;
            area.AxisY.MajorGrid.LineColor = System.Drawing.Color.Gainsboro;
            area.AxisY.LabelStyle.Format = "0.00";
            _chart.ChartAreas.Add(area);

            Series series = new Series("rate")
            {
                ChartType = SeriesChartType.Line,
                XValueType = ChartValueType.Date,
                BorderWidth = 3,
                MarkerStyle = MarkerStyle.Circle,
                MarkerSize = 8,
                Color = UiHelper.Primary
            };
            _chart.Series.Add(series);
        }

        public override void OnPageActivated()
        {
            RateArchive archive = State.Archive;

            _cmbCurrency.Items.Clear();
            foreach (string code in archive.AllCurrencyCodes().Where(c => c != "USD"))
                _cmbCurrency.Items.Add(code);
            if (_cmbCurrency.Items.Count > 0)
                _cmbCurrency.SelectedItem = _cmbCurrency.Items.Contains("ILS") ? "ILS" : _cmbCurrency.Items[0];

            if (!archive.IsEmpty)
            {
                _dtFrom.Value = archive.Dates[0];
                _dtTo.Value = archive.Dates[archive.Dates.Count - 1];
                ShowChart(false);
            }
            else
            {
                _lblStats.Text = "لا توجد أسعار متاحة.";
            }
        }

        private void ShowChart(bool showMessages)
        {
            Series series = _chart.Series["rate"];
            series.Points.Clear();

            string code = _cmbCurrency.SelectedItem as string;
            if (code == null)
            {
                if (showMessages) ShowInfo("لا توجد عملات متاحة للتحليل.");
                return;
            }

            DateTime from = _dtFrom.Value.Date;
            DateTime to = _dtTo.Value.Date;
            if (from > to)
            {
                _lblStats.Text = "";
                ShowError("تاريخ البداية يجب أن يكون قبل أو يساوي تاريخ النهاية.");
                return;
            }

            List<ChartPoint> points = State.Analyzer.BuildPoints(State.Archive, from, to, code);
            HistoryStats stats = State.Analyzer.Analyze(points);

            if (stats == null)
            {
                _lblStats.Text = "لا توجد بيانات للفترة المحددة.";
                if (showMessages) ShowInfo("لا توجد بيانات للعملة " + code + " في الفترة المحددة.");
                return;
            }

            foreach (ChartPoint p in points)
                series.Points.AddXY(p.Date, (double)p.Rate);

            ChartArea area = _chart.ChartAreas["main"];
            area.AxisX.IntervalType = DateTimeIntervalType.Days;
            area.AxisX.Interval = points.Count <= 10 ? 1 : Math.Ceiling(points.Count / 10.0);

            decimal pad = (stats.Max - stats.Min) * 0.2m;
            if (pad == 0m) pad = 0.01m;
            area.AxisY.Minimum = (double)(stats.Min - pad);
            area.AxisY.Maximum = (double)(stats.Max + pad);

            CultureInfo inv = CultureInfo.InvariantCulture;
            _lblStats.Text = "عدد الأيام: " + stats.Days
                + "     |     أدنى: " + stats.Min.ToString("F4", inv)
                + "     |     أعلى: " + stats.Max.ToString("F4", inv)
                + "     |     المتوسط: " + stats.Average.ToString("F4", inv);
        }
    }
}
