using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data;
using MySql.Data.MySqlClient;

namespace menghubungkanMysql
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btn_konek_Click(object sender, EventArgs e)
        {
            
        }

        private void flowLayoutPanel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string host = "localhost";
            string user = "root";
            string pass = "";
            string db = "kelasrpla";
            string connStr = "server=" + host + ";user=" + user + ";database=" + db + ";password=" + pass;
            MySqlConnection conn = new MySqlConnection(connStr);

            string query = "insert into siswa (nisn,nama,jk,tgl_Lahir) value ('" + txtnisn.Text + "','" + txtnama.Text + "','" + txtjk.Text + "','" + txtlahir.Text + "');";
            //label5.Text = query;
            //string query = "delete from siswa where nisn="+txtnisn.Text+";";
            MySqlCommand perintah = new MySqlCommand(query, conn);
            MySqlDataReader reader;
            conn.Open();
            reader = perintah.ExecuteReader();
            MessageBox.Show("Data Telah Masuk!");
            conn.Close();
        }
    }
}
