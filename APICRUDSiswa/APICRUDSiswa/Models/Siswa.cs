using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace APICRUDSiswa.Models
{
    public class Siswa
    {
        public string id { get; set; }
        public string nama_lengkap { get; set; }
        public string username { get; set; }
        public string password { get; set; }
        public string alamat { get; set; }
    }
}
