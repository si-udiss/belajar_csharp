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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        Boolean buka = false;

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (buka == false)
            {
                panel1.Width -= 25;
                if (panel1.Width <= 0)
                {
                    panel1.Width = 0;
                    timer1.Stop();
                    buka = true;
                }
            }
            else
            {
                panel1.Width += 25;
                if (panel1.Width >= 163)
                {
                    panel1.Width = 163;
                    timer1.Stop();
                    buka = false;
                }
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            flowLayoutPanel2.Height = 0;

            Beranda beranda = new Beranda() { TopMost = true, TopLevel = false };
            KF.untukForm(beranda, panel5);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Anggota anggota = new Anggota() { TopMost = true, TopLevel = false };
            KF.untukForm(anggota, panel5);
        }

        Boolean open = true;

        private void timer2_Tick(object sender, EventArgs e)
        {
            if (open == false)
            {
                flowLayoutPanel2.Height -= 20;
                if (flowLayoutPanel2.Height <= 0)
                {
                    flowLayoutPanel2.Height = 0;
                    timer2.Stop();
                    open = true;
                }
            }
            else
            {
                flowLayoutPanel2.Height += 20;
                if (flowLayoutPanel2.Height >= 142)
                {
                    flowLayoutPanel2.Height = 142;
                    timer2.Stop();
                    open = false;
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            timer2.Start();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            DialogTanya DT = new DialogTanya("Logout!", "Apakah Anda Ingin Keluar?", Properties.Resources.Exit_Sign_50px);
            DialogResult keluar = DT.ShowDialog();

            if (keluar == DialogResult.Yes)
            {
                KF.login.Visible = true;
                this.Hide();
                
                Beranda beranda = new Beranda() { TopMost = true, TopLevel = false };
                KF.untukForm(beranda, panel5);
                flowLayoutPanel2.Height = 0;
                open = true;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Beranda beranda = new Beranda() { TopMost = true, TopLevel = false};
            KF.untukForm(beranda, panel5);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Buku buku = new Buku() { TopMost = true, TopLevel = false };
            KF.untukForm(buku, panel5);
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
