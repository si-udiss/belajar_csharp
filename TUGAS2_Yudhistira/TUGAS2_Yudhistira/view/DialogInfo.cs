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
    public partial class DialogInfo : Form
    {
        public DialogInfo(string pesan, Image gambar, Image close)
        {
            InitializeComponent();
            this.label1.Text = pesan;
            pictureBox1.Image = gambar;
            pictureBox2.Image = close;
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            Opacity += .1;
        }

        private void DialogInfo_Load(object sender, EventArgs e)
        {
            timer1.Start();
            KF.untukrounded(this, 7, 7, 7, 7);
            KF.untukrounded(panel1, 7, 7, 7, 7);
        }
    }
}
