using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TUGAS2_Yudhistira.model
{
    class buku_m
    {
        string judul, penulis, penerbit, tahun_terbit, stok, genre;

        public buku_m()
        {

        }

        public buku_m(string judul, string penulis, string penerbit, string tahun_terbit, string stok, string genre)
        {
            this.Judul = judul;
            this.Penulis = penulis;
            this.Penerbit = penerbit;
            this.Tahun_terbit = tahun_terbit;
            this.Stok = stok;
            this.Genre = genre;
        }

        public string Judul { get => judul; set => judul = value; }
        public string Penulis { get => penulis; set => penulis = value; }
        public string Penerbit { get => penerbit; set => penerbit = value; }
        public string Tahun_terbit { get => tahun_terbit; set => tahun_terbit = value; }
        public string Stok { get => stok; set => stok = value; }
        public string Genre { get => genre; set => genre = value; }
    }
}
