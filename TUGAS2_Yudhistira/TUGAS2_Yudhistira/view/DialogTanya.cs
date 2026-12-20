using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TUGAS2_Yudhistira
{
    public partial class DialogTanya : Form
    {
        public DialogTanya(string pesanAtas, string pesanBawah, Image gambar)
        {
            InitializeComponent();
            this.label1.Text = pesanAtas;
            this.label2.Text = pesanBawah;
            pictureBox1.Image = gambar;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Yes;
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.DialogResult= DialogResult.No;
            this.Close();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            Opacity += .1;
        }

        private void DialogTanya_Load(object sender, EventArgs e)
        {
            timer1.Start();
            KF.untukrounded(this, 7, 7, 7, 7);
            KF.untukrounded(panel1, 7, 7, 7, 7);
        }
    }
}
