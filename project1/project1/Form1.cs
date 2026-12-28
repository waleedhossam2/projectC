using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace project1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // عند رجوع شاشة الدخول بعد تسجيل الخروج: امسح كلمة المرور
            VisibleChanged += (s, e) =>
            {
                if (Visible)
                {
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            };
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;

            chkShowPassword.Text = chkShowPassword.Checked
                ? "اخفاء كلمة المرور"
                : "اظهار كلمة المرور";
        }

        private void butt_1_Click(object sender, EventArgs e)
        {
            Login();
        }

        private void Login()
        {
            string username = txtUsername.Text.ToString();
            string pass = txtPassword.Text.ToString();
            if (username == "" || pass == "")
            {
                MessageBox.Show("الرجاء ادخال اسم المستخدم و كلمة المرور", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else if (username == "Admin" && pass == "123")
            {
                Form2 main = new Form2();
                main.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show(" اسم المستخدم و كلمة المرور غير صحيح", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
                txtUsername.Focus();
            }
            txtUsername.Text = username;

        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                Login();
            }
        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

    }
}