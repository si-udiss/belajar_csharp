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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace TUGAS2_Yudhistira
{
    public partial class Buku : Form
    {
        public Buku()
        {
            InitializeComponent();
        }

        Koneksi kode = new Koneksi();
        buku_m book = new buku_m();
        string id;
        string kondisi = "Simpan";

        public void Tampil()
        {
            dataGridView1.DataSource = kode.ShowData("SELECT * FROM tbuku");
            dataGridView1.Columns[2].HeaderText = "ID";
            dataGridView1.Columns[3].HeaderText = "Judul";
            dataGridView1.Columns[4].HeaderText = "Penulis";
            dataGridView1.Columns[5].HeaderText = "Penerbit";
            dataGridView1.Columns[6].HeaderText = "Tahun Terbit";
            dataGridView1.Columns[7].HeaderText = "Stok";
            dataGridView1.Columns[8].HeaderText = "Genre";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (kondisi == "Simpan")
            {
                if (txtnama.Text == "" || txtemail.Text == "" || txtalamat.Text == "" || numterbit.Value == 0 || numstok.Value == 0 || combogenre.Text == "")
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
                        buku bk = new buku();
                        book.Judul = txtnama.Text;
                        book.Penulis = txtemail.Text;
                        book.Penerbit = txtalamat.Text;
                        book.Tahun_terbit = numterbit.Value.ToString();
                        book.Stok = numstok.Value.ToString();
                        book.Genre = combogenre.Text;

                        bk.Insert(book);

                        Tampil();
                    }
                }
            }
            else if (kondisi == "Ubah")
            {
                if (txtnama.Text == "" || txtemail.Text == "" || txtalamat.Text == "" || numterbit.Value == 0 || numstok.Value == 0 || combogenre.Text == "")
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
                        buku bk = new buku();
                        book.Judul = txtnama.Text;
                        book.Penulis = txtemail.Text;
                        book.Penerbit = txtalamat.Text;
                        book.Tahun_terbit = numterbit.Value.ToString();
                        book.Stok = numstok.Value.ToString();
                        book.Genre = combogenre.Text;

                        bk.Update(book, id);

                        Tampil();
                    }
                }
            }
            KF.bersih(panel1);
        }

        private void dataGridView1_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {

        }

        private void Buku_Load(object sender, EventArgs e)
        {
            KF.untukrounded(button1, 7, 7, 7, 7);
            KF.untukrounded(panel3, 7, 7, 7, 7);
            Tampil();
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
                    numterbit.Value = Convert.ToDecimal(dataGridView1.Rows[e.RowIndex].Cells[6].Value);
                    numstok.Value = Convert.ToDecimal(dataGridView1.Rows[e.RowIndex].Cells[7].Value);
                    combogenre.Text = dataGridView1.Rows[e.RowIndex].Cells[8].Value.ToString();
                }
            }
            else if (idxKolom == 1)
            {
                DialogTanya DT = new DialogTanya("Menghapus Data", "Yakin Ingin Menghapus?", Properties.Resources.Error_50px);
                DialogResult DR = DT.ShowDialog();

                if (DR == DialogResult.Yes)
                {
                    id = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
                    buku bk = new buku();
                    bk.Delete(id);

                    Tampil();
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = kode.ShowData("SELECT * FROM tbuku WHERE judul LIKE '%' '" + textBox6.Text + "' '%';");
        }

        private void combogenre_Click(object sender, EventArgs e)
        {
            combogenre.Items.Clear();
            combogenre.Items.Add("Filsafat");
            combogenre.Items.Add("Ekonomi");
            combogenre.Items.Add("Edukasi");
            combogenre.Items.Add("Sejarah");
        }

        private void Buku_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
