using System;
using System.Drawing;
using System.Windows.Forms;

namespace project1
{
    public partial class Form2 : Form
    {
        private bool _loggingOut = false;

        public Form2()
        {
            InitializeComponent();
            pnlContent.BringToFront();

            // إغلاق البرنامج إذا انغلقت النافذة بزر X (مش تسجيل خروج)
            FormClosed += (s, e) =>
            {
                if (!_loggingOut) Application.Exit();
            };

            // ربط زر أسعار العملات مباشرة من الكود
            btnRates.Click += (s, e) =>
            {
                Highlight(btnRates);
                ShowForm(new RatesForm());
            };

            BtnHome_Click(null, null);
        }

        // عرض أي فورم داخل المساحة البيضاء
        private void ShowForm(Form form)
        {
            pnlContent.Controls.Clear();
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(form);
            form.Show();
        }

        // تلوين الزر المختار
        private void Highlight(Button active)
        {
            foreach (Control c in pnlSidebar.Controls)
                c.BackColor = Color.FromArgb(23, 58, 94);
            active.BackColor = Color.FromArgb(34, 106, 163);
        }

        // فتح شاشة التحويل بزوج محدد (تستخدمه المفضلة)
        public void OpenConvert(string from, string to)
        {
            Highlight(btnConvert);
            ConvertForm f = new ConvertForm();
            f.SetPair(from, to);
            ShowForm(f);
        }

        private void BtnHome_Click(object sender, EventArgs e)
        {
            Highlight(btnHome);
            ShowForm(new HomeForm());
        }

        // أزرار: التحويل، المفضلة، التحليل التاريخي
        private void BtnPage_Click(object sender, EventArgs e)
        {
            Highlight((Button)sender);

            if (sender == btnConvert)
                ShowForm(new ConvertForm());
            else if (sender == btnFavorites)
                ShowForm(new FavoritesForm(OpenConvert));
            else if (sender == btnHistory)
                ShowForm(new HistoryForm());
        }

        private void BtnMenu_Click(object sender, EventArgs e)
        {
            bool collapse = pnlSidebar.Width == 180;
            pnlSidebar.Width = collapse ? 50 : 180;

            foreach (Control c in pnlSidebar.Controls)
                if (c != btnMenu)
                    c.Visible = !collapse;

            btnMenu.Text = collapse ? "☰" : "☰ القائمة";
        }

        // تسجيل الخروج: مسح المفضلة والعودة لشاشة الدخول
        private void BtnLogout_Click(object sender, EventArgs e)
        {
            _loggingOut = true;
            RateStore.Favorites.Clear();

            foreach (Form f in Application.OpenForms)
            {
                if (f is Form1)
                {
                    f.Show();
                    break;
                }
            }
            this.Close();
        }

        private void pnlContent_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}