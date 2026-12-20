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
using TUGAS2_Yudhistira.controller;
using TUGAS2_Yudhistira.model;

namespace TUGAS2_Yudhistira
{
    public partial class Anggota : Form
    {
        Koneksi kode = new Koneksi();
        anggota_m aggt = new anggota_m();
        string id;
        string kondisi = "Simpan";

        public void Tampil()
        {
            dataGridView1.DataSource = kode.ShowData("select * from tanggota");
            dataGridView1.Columns[2].HeaderText = "ID";
            dataGridView1.Columns[3].HeaderText = "Nama";
            dataGridView1.Columns[4].HeaderText = "Email";
            dataGridView1.Columns[5].HeaderText = "Alamat";
            dataGridView1.Columns[6].HeaderText = "Username";
            dataGridView1.Columns[7].HeaderText = "Password";
        }

        public Anggota()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (kondisi == "Simpan") 
            {
                if (txtnama.Text == "" || txtemail.Text == "" || txtalamat.Text == "" || txtuser.Text == "" || txtpass.Text == "")
                {
                    DialogInfo DI = new DialogInfo("Data Tidak Boleh Kosong!", Properties.Resources.Error_50px, Properties.Resources.Close_Window_50px);
                    DI.ShowDialog();
                }

                else
                {
                    DialogTanya DT = new DialogTanya("Data Sudah Lengkap!", "Yakin Ingin Menyimpan?", Properties.Resources.Add_Property_50px);
                    DialogResult DR = DT.ShowDialog();

                    if (DR == DialogResult.Yes)
                    {
                        anggota agt = new anggota();
                        aggt.Nama = txtnama.Text;
                        aggt.Email = txtemail.Text;
                        aggt.Alamat = txtalamat.Text;
                        aggt.Username = txtuser.Text;
                        aggt.Password = txtpass.Text;

                        agt.Insert(aggt);

                        Tampil();
                    }
                }
            }
            else if(kondisi == "Ubah")
            {
                if (txtnama.Text == "" || txtemail.Text == "" || txtalamat.Text == "" || txtuser.Text == "" || txtpass.Text == "")
                {
                    DialogInfo DI = new DialogInfo("Data Tidak Boleh Kosong!", Properties.Resources.Error_50px, Properties.Resources.Close_Window_50px);
                    DI.ShowDialog();
                }

                else
                {
                    DialogTanya DT = new DialogTanya("Data Sudah Lengkap!", "Yakin Ingin Mengubah?", Properties.Resources.Edit_Property_50px);
                    DialogResult DR = DT.ShowDialog();

                    if (DR == DialogResult.Yes)
                    {
                        anggota agt = new anggota();
                        aggt.Nama = txtnama.Text;
                        aggt.Email = txtemail.Text;
                        aggt.Alamat = txtalamat.Text;
                        aggt.Username = txtuser.Text;
                        aggt.Password = txtpass.Text;

                        agt.Update(aggt, id);

                        Tampil();
                    }
                }
            }
            KF.bersih(panel1);
        }

        private void Anggota_Load(object sender, EventArgs e)
        {
            KF.untukrounded(button1, 7, 7, 7, 7);
            KF.untukrounded(panel3, 7, 7, 7, 7);
            Tampil();
        }

        private void Anggota_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int idxKolom = dataGridView1.CurrentCell.ColumnIndex;

            if (idxKolom == 0)
            {
                DialogTanya DT = new DialogTanya("Mengubah Data", "Yakin Ingin Mengubah?", Properties.Resources.Error_50px);
                DialogResult DR = DT.ShowDialog();

                if (DR == DialogResult.Yes)
                {
                    kondisi = "Ubah";
                    
                    id = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
                    txtnama.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
                    txtemail.Text = dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();
                    txtalamat.Text = dataGridView1.Rows[e.RowIndex].Cells[5].Value.ToString();
                    txtuser.Text = dataGridView1.Rows[e.RowIndex].Cells[6].Value.ToString();
                    txtpass.Text = dataGridView1.Rows[e.RowIndex].Cells[7].Value.ToString();
                }
            }
            else if (idxKolom == 1)
            {
                DialogTanya DT = new DialogTanya("Menghapus Data", "Yakin Ingin Menghapus?", Properties.Resources.Error_50px);
                DialogResult DR = DT.ShowDialog();

                if (DR == DialogResult.Yes)
                {
                    id = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
                    anggota agt = new anggota();
                    agt.Delete(id);

                    Tampil();
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = kode.ShowData("SELECT * FROM tanggota WHERE nama LIKE '%' '" + textBox6.Text + "' '%';");
        }
    }
}
