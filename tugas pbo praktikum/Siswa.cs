using System;
using System.Collections.Generic;
using System.Text;

namespace tugas_pbo_praktikum
{
    public class Siswa : Orang
    {
        public string kelas;

        public Siswa(string nama, int umur, string kelas) : base(nama, umur)
        {
            this.kelas = kelas;
        }

        public void Belajar()
        {
            Console.WriteLine($"{nama} tadi sedang belajar Matematika di kelas {kelas}.");
        }

        public override void Aktivitas()
        {
            Console.WriteLine($"{nama} sedang belajar di kelas {kelas}.");
        }
    }
}
