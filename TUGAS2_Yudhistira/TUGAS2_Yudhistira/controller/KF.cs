using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TUGAS2_Yudhistira
{
    class KF
    {
        public static Login login = new Login();
        public static Form1 konten = new Form1();
        public static Buku buku = new Buku();
        public static Anggota anggota = new Anggota();

        public static void untukForm(Form form, Panel panel)
        {
            panel.Controls.Clear();
            panel.Controls.Add(form);
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            form.Show();
        }

        public static void bersih(Control kontrolapa)
        {
            foreach (Control panelapa in kontrolapa.Controls)
            {
                if (panelapa is TextBox)
                {
                    ((TextBox)panelapa).Text = "";
                }
                else if(panelapa is NumericUpDown)
                {
                    ((NumericUpDown)panelapa).Value = 0;
                }
                else if (panelapa is ComboBox)
                {
                    ((ComboBox)panelapa).Text = "";
                    ((ComboBox)panelapa).Items.Clear();
                }
                else if (panelapa.Controls.Count > 0)
                {
                    bersih(panelapa);
                }
            }
        }

        public static void untukrounded(Control ctrlapa, int kiriatas, int kananatas, int kananbawah, int kiribawah)
        {
            int borderRadius = 10; //Radius Untuk Sudut
            GraphicsPath path = new GraphicsPath();
            path.StartFigure();

            //Sudut Kiri Atas
            path.AddArc(new Rectangle(0, 0, kiriatas, kiriatas), 180, 90);

            //Garis Dari Kiri Atas Ke Kanan Atas
            path.AddLine(borderRadius, 0, ctrlapa.Width - borderRadius, 0);

            //Sudut Kanan Atas
            path.AddArc(new Rectangle(ctrlapa.Width - kananatas, 0, kananatas, kananatas), 270, 90);

            //Garis Dari Kanan Atas Ke Kanan Bawah
            path.AddLine(ctrlapa.Width, borderRadius, ctrlapa.Width, ctrlapa.Height - borderRadius);

            //Sudut Kanan Bawah
            path.AddArc(new Rectangle(ctrlapa.Width - kananbawah, ctrlapa.Height - kananbawah, kananbawah, kananbawah), 0, 90);

            //Garis Dari Kanan Bawah Ke Kiri Bawah
            path.AddLine(ctrlapa.Width - borderRadius, ctrlapa.Height, borderRadius, ctrlapa.Height);
            path.AddArc(new Rectangle(0, ctrlapa.Height - kiribawah, kiribawah, kiribawah), 90, 90);

            //Garis Dari Kiri Bawah Ke Kiri Atas
            path.AddLine(0, ctrlapa.Height - borderRadius, 0, borderRadius);
            path.CloseFigure();
            ctrlapa.Region = new Region(path);
        }
    }
}
