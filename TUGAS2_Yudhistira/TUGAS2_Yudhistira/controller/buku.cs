using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TUGAS2_Yudhistira.model;

namespace TUGAS2_Yudhistira.controller
{
    class buku
    {
        Koneksi koneksi = new Koneksi();

        public bool Insert(buku_m buku)
        {
            Boolean status = false;
            try
            {
                koneksi.OpenConn();
                koneksi.RunQuery("INSERT INTO tbuku (judul, penulis, penerbit, tahun_terbit, stok, genre) VALUES ('" + buku.Judul + "','" + buku.Penulis + "','" + buku.Penerbit + "','" + buku.Tahun_terbit + "','" + buku.Stok + "','" + buku.Genre + "');");
                status = true;
                DialogInfo DI = new DialogInfo("Data Telah Ditambahkan", Properties.Resources.Add_Property_50px, Properties.Resources.Close_Window_50px);
                DI.ShowDialog();
                koneksi.CloseConn();
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message, "Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return status;
        }

        public bool Update(buku_m buku, string id)
        {
            Boolean status = false;
            try
            {
                koneksi.OpenConn();
                koneksi.RunQuery("UPDATE tbuku SET judul='" + buku.Judul + "',penulis='" + buku.Penulis + "',penerbit='" + buku.Penerbit + "',tahun_terbit='" + buku.Tahun_terbit + "',stok='" + buku.Stok + "',genre='" + buku.Genre +  "' WHERE id='" + id + "';");
                status = true;
                DialogInfo DI = new DialogInfo("Data Telah Diubah", Properties.Resources.Edit_Property_50px, Properties.Resources.Close_Window_50px);
                DI.ShowDialog();
                koneksi.CloseConn();
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message, "Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return status;
        }

        public bool Delete(string id)
        {
            Boolean status = false;
            try
            {
                koneksi.OpenConn();
                koneksi.RunQuery("DELETE FROM tbuku WHERE id='" + id + "';");
                status = true;
                DialogInfo DI = new DialogInfo("Data Telah Dihapus", Properties.Resources.Full_Trash_50px, Properties.Resources.Close_Window_50px);
                DI.ShowDialog();
                koneksi.CloseConn();
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message, "Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return status;
        }
    }
}
