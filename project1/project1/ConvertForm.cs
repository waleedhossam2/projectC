using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace project1
{
    public partial class ConvertForm : Form
    {
        public ConvertForm()
        {
            InitializeComponent();

            // نتيجة التحويل وسعر الصرف تظهر بالترتيب الصحيح (ILS بعد الرقم)
            txtResult.RightToLeft = RightToLeft.No;
            lblRate.RightToLeft = RightToLeft.No;

            if (RateStore.Archive.Count == 0)
                RateStore.LoadFolder();

            DayRates latest = RateStore.Latest;
            if (latest == null)
            {
                MessageBox.Show("لا توجد أسعار محملة", "تنبيه");
                return;
            }

            List<string> codes = new List<string>(latest.Rates.Keys);
            cmbFrom.DataSource = codes;
            cmbTo.DataSource = new List<string>(codes);
            cmbFrom.SelectedItem = "USD";
            cmbTo.SelectedItem = "ILS";
            txtAmount.Text = "100";
            lblDate.Text = "أحدث تاريخ للأسعار: " + latest.Date.ToString("yyyy-MM-dd");

            btnConvert.Click += (s, e) => DoConvert();
            btnSwap.Click += BtnSwap_Click;
            btnAddFavorite.Click += BtnAddFavorite_Click;
            txtAmount.TextChanged += (s, e) => DoConvert();
            cmbFrom.SelectedIndexChanged += (s, e) => DoConvert();
            cmbTo.SelectedIndexChanged += (s, e) => DoConvert();

            DoConvert();
        }

        // تحديد العملتين من المفضلة
        public void SetPair(string from, string to)
        {
            cmbFrom.SelectedItem = from;
            cmbTo.SelectedItem = to;
        }

        private void DoConvert()
        {
            DayRates latest = RateStore.Latest;
            if (latest == null || cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null)
                return;

            decimal amount;
            if (!decimal.TryParse(txtAmount.Text, out amount) || amount < 0)
            {
                txtResult.Text = "";
                lblRate.Text = "أدخل مبلغًا رقميًا غير سالب";
                return;
            }

            string from = cmbFrom.SelectedItem.ToString();
            string to = cmbTo.SelectedItem.ToString();
            decimal unit = latest.Rates[to] / latest.Rates[from];

            txtResult.Text = (amount * unit).ToString("0.0000") + " " + to;
            lblRate.Text = "1 " + from + " = " + unit.ToString("0.000000") + " " + to;
        }

        private void BtnSwap_Click(object sender, EventArgs e)
        {
            object from = cmbFrom.SelectedItem;
            cmbFrom.SelectedItem = cmbTo.SelectedItem;
            cmbTo.SelectedItem = from;
            DoConvert();
        }

        private void BtnAddFavorite_Click(object sender, EventArgs e)
        {
            string from = cmbFrom.SelectedItem.ToString();
            string to = cmbTo.SelectedItem.ToString();

            foreach (var pair in RateStore.Favorites)
            {
                if (pair.Item1 == from && pair.Item2 == to)
                {
                    MessageBox.Show("هذا الزوج موجود مسبقًا في المفضلة", "تنبيه");
                    return;
                }
            }
            RateStore.Favorites.Add(Tuple.Create(from, to));
            MessageBox.Show("تمت الإضافة للمفضلة", "تم");
        }

        private void ConvertForm_Load(object sender, EventArgs e)
        {

        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }
    }
}