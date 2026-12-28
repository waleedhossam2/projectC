using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace project1
{
    public partial class RatesForm : Form
    {
        // كل التواريخ مع بياناتها، المفتاح هو التاريخ كنص
        private Dictionary<string, ExchangeRateData> allData = new Dictionary<string, ExchangeRateData>();

        public RatesForm()
        {
            InitializeComponent();

            // إعداد الجدول
            dgvRates.Columns.Add("Currency", "العملة");
            dgvRates.Columns.Add("Rate", "السعر مقابل الدولار");
            dgvRates.AllowUserToAddRows = false;
            dgvRates.ReadOnly = true;
            dgvRates.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            cmbDate.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDate.SelectedIndexChanged += cmbDate_SelectedIndexChanged;

            LoadFiles();
        }

        // قراءة كل ملفات JSON من مجلد Data
        private void LoadFiles()
        {
            string folder = Path.Combine(Application.StartupPath, "Data");

            foreach (string file in Directory.GetFiles(folder, "*.json"))
            {
                string json = File.ReadAllText(file);
                ExchangeRateData data = JsonConvert.DeserializeObject<ExchangeRateData>(json);
                string key = data.Date.ToString("yyyy-MM-dd");
                allData[key] = data;
                cmbDate.Items.Add(key);
            }

            if (cmbDate.Items.Count > 0)
                cmbDate.SelectedIndex = 0;
        }

        // لما تختار تاريخ، اعرض أسعاره بالجدول
        private void cmbDate_SelectedIndexChanged(object sender, EventArgs e)
        {
            ExchangeRateData data = allData[cmbDate.SelectedItem.ToString()];

            dgvRates.Rows.Clear();
            foreach (KeyValuePair<string, decimal> pair in data.Rates)
                dgvRates.Rows.Add(pair.Key, pair.Value);
        }
    }
}