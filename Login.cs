using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Red_Doorz
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true)
            {
                TXT_PASS.UseSystemPasswordChar = false;
            }
            else
            {
                TXT_PASS.UseSystemPasswordChar = true;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = "irfansatya75@gmail.com";
            string password = "irfan";

            if (TXT_USER.Text == username && TXT_PASS.Text == password)
            {
                this.Hide();
                Booking Form = new Booking();
                Form.ShowDialog();
            }
            else
            {
                MessageBox.Show("Username / Password Yang Anda Masukkan Salah!");
            }
        }
    }
}
