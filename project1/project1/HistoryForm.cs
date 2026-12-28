using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace project1
{
    public partial class HistoryForm : Form
    {
        public HistoryForm()
        {
            InitializeComponent();

            lblStats.RightToLeft = RightToLeft.No;

            if (RateStore.Archive.Count == 0)
                RateStore.LoadFolder();

            DayRates latest = RateStore.Latest;
            if (latest == null)
            {
                MessageBox.Show("لا توجد أسعار محملة", "تنبيه");
                return;
            }

            // قائمة العملات بدون USD
            List<string> codes = latest.Rates.Keys.Where(c => c != "USD").ToList();
            cmbCurrency.DataSource = codes;
            if (codes.Contains("ILS")) cmbCurrency.SelectedItem = "ILS";

            // تواريخ افتراضية: أول وآخر يوم متوفر
            dtpFrom.Value = RateStore.Archive.Keys[0];
            dtpTo.Value = RateStore.Archive.Keys[RateStore.Archive.Count - 1];

            btnShow.Click += BtnShow_Click;
        }

        private void BtnShow_Click(object sender, EventArgs e)
        {
            DateTime from = dtpFrom.Value.Date;
            DateTime to = dtpTo.Value.Date;

            if (from > to)
            {
                MessageBox.Show("تاريخ البداية يجب أن يكون قبل تاريخ النهاية", "تنبيه");
                return;
            }
            if (cmbCurrency.SelectedItem == null) return;
            string code = cmbCurrency.SelectedItem.ToString();

            // نأخذ الأيام الموجودة فقط ضمن الفترة (مرتبة أصلًا) بدون اختلاق قيم
            List<KeyValuePair<DateTime, decimal>> points = new List<KeyValuePair<DateTime, decimal>>();
            foreach (var day in RateStore.Archive)
            {
                if (day.Key >= from && day.Key <= to && day.Value.Rates.ContainsKey(code))
                    points.Add(new KeyValuePair<DateTime, decimal>(day.Key, day.Value.Rates[code]));
            }

            Series series = chartRates.Series[0];
            series.Points.Clear();

            if (points.Count == 0)
            {
                lblStats.Text = "لا توجد بيانات في هذه الفترة";
                MessageBox.Show("لا توجد بيانات في الفترة المختارة", "تنبيه");
                return;
            }

            // رسم الخط
            series.XValueType = ChartValueType.Date;
            foreach (var p in points)
                series.Points.AddXY(p.Key, p.Value);

            ChartArea area = chartRates.ChartAreas[0];
            area.AxisX.LabelStyle.Format = "dd-MM";
            area.AxisX.IntervalType = DateTimeIntervalType.Days;
            area.AxisX.Interval = 1;
            area.AxisX.Title = "التاريخ";
            area.AxisY.Title = code + " لكل دولار";
            area.AxisY.IsStartedFromZero = false;
            area.AxisY.LabelStyle.Format = "0.00";

            // الإحصاءات
            List<decimal> values = points.Select(p => p.Value).ToList();
            lblStats.Text = "عدد الأيام: " + values.Count
                + " | أدنى: " + values.Min().ToString("0.0000")
                + " | أعلى: " + values.Max().ToString("0.0000")
                + " | المتوسط: " + values.Average().ToString("0.0000");
        }
    }
}