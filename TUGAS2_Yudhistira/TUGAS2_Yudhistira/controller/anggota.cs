using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TUGAS2_Yudhistira.model;

namespace TUGAS2_Yudhistira.controller
{
    class anggota
    {
        Koneksi koneksi = new Koneksi();

        public bool Insert(anggota_m anggota)
        {
            Boolean status = false;
            try
            {
                koneksi.OpenConn();
                koneksi.RunQuery("INSERT INTO tanggota (nama, email, alamat, username, password) VALUES ('" + anggota.Nama + "','" + anggota.Email + "','" + anggota.Alamat + "','" + anggota.Username + "','" + anggota.Password + "');");
                status = true;
                DialogInfo DI = new DialogInfo("Data Telah Ditambahkan", Properties.Resources.Add_Property_50px, Properties.Resources.Close_Window_50px);
                DI.ShowDialog();
                koneksi.CloseConn();
            }
            catch(Exception e)
            {
                MessageBox.Show(e.Message,"Gagal",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
            return status;
        }

        public bool Update(anggota_m anggota, string id)
        {
            Boolean status = false;
            try
            {
                koneksi.OpenConn();
                koneksi.RunQuery("UPDATE tanggota SET nama='" + anggota.Nama + "',email='" + anggota.Email + "',alamat='" + anggota.Alamat + "',username='" + anggota.Username + "',password='" + anggota.Password + "' WHERE id='" + id + "';");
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
                koneksi.RunQuery("DELETE FROM tanggota WHERE id='" + id + "';");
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
