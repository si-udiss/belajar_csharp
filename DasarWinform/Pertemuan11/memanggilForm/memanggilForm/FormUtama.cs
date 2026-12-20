using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace memanggilForm
{
    public partial class FormUtama : Form
    {
        Form1 Formsatu;
        Form2 Formdua;

        void Formsatu_FormClosed(object sender, FormClosedEventArgs e)
        {
            Formsatu = null;
        }
        void Formdua_FormClosed(object sender, FormClosedEventArgs e)
        {
            Formdua = null;
        }
        public FormUtama()
        {
            InitializeComponent();
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (Formsatu == null)
            {
                Formsatu = new Form1();
                Formsatu.FormClosed += new FormClosedEventHandler(Formsatu_FormClosed);
                Formsatu.Show();
            }
            else
            {
                Formsatu.Activate();
            }
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            if (Formdua == null)
            {
                Formdua = new Form2();
                Formdua.FormClosed += new FormClosedEventHandler(Formdua_FormClosed);
                Formdua.Show();
            }
            else
            {
                Formdua.Activate();
            }
        }
    }
}
