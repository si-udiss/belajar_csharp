using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TUGAS2_Yudhistira.model
{
    class anggota_m
    {
        string nama, email, alamat, username, password;

        public anggota_m()
        {

        }

        public anggota_m(string nama, string email, string alamat, string username, string password)
        {
            this.Nama = nama;
            this.Email = email;
            this.Alamat = alamat;
            this.Username = username;
            this.Password = password;
        }
        public string Nama { get => nama; set => nama = value; }
        public string Email { get => email; set => email = value; }
        public string Alamat { get => alamat; set => alamat = value; }
        public string Username { get => username; set => username = value; }
        public string Password { get => password; set => password = value; }
    }
}
