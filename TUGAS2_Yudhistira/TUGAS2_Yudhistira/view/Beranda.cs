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
    public partial class Beranda : Form
    {
        public Beranda()
        {
            InitializeComponent();
        }

        private void Beranda_Load(object sender, EventArgs e)
        {
            KF.untukrounded(panel2, 12, 12, 12, 12);
            KF.untukrounded(panel3, 12, 12, 12, 12);
            KF.untukrounded(panel4, 12, 12, 12, 12);
            KF.untukrounded(panel6, 12, 12, 12, 12);
            KF.untukrounded(panel9, 12, 12, 12, 12);
            KF.untukrounded(panel10, 12, 12, 12, 12);
            KF.untukrounded(panel12, 12, 12, 12, 12);
            KF.untukrounded(panel13, 12, 12, 12, 12);
            KF.untukrounded(panel14, 12, 12, 12, 12);
            KF.untukrounded(panel15, 12, 12, 12, 12);
            KF.untukrounded(panel16, 12, 12, 12, 12);
            KF.untukrounded(panel17, 12, 12, 12, 12);
        }
    }
}
