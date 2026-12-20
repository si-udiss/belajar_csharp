using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TUGAS2_Yudhistira
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            String user = "Udis";
            String pass = "30";

            if (txtuser.Text == user && txtPass.Text == pass)
            {
                KF.konten.Visible = true;
                this.Hide();
                txtuser.Clear();
                txtPass.Text = "";
                checkBox1.Checked = false;
                txtPass.UseSystemPasswordChar = true;
            }
            else
            {
                DialogInfo DI = new DialogInfo("Username Atau Password Salah!", Properties.Resources.Wrong_Pincode_50px, Properties.Resources.Close_Window_50px);
                DI.ShowDialog();
            }
        }

        private void Login_Load(object sender, EventArgs e)
        {
            KF.untukrounded(panel4, 7, 7, 7, 7);
        }

        private void Login_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox1_Click(object sender, EventArgs e)
        {
            if(checkBox1.Checked == true)
            {
                txtPass.UseSystemPasswordChar = false;
            }
            else
            {
                txtPass.UseSystemPasswordChar = true;
            }
        }
    }
}
