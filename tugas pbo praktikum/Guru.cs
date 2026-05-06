using System;
using System.Collections.Generic;
using System.Text;

namespace tugas_pbo_praktikum
{
    public class Guru : Orang
    {
        public string mataPelajaran;

        public Guru(string nama, int umur, string mataPelajaran) : base(nama, umur)
        {
            this.mataPelajaran = mataPelajaran;
        }

        public void Mengajar()
        {
            Console.WriteLine($"{nama} mengajar mata pelajaran {mataPelajaran}.");
        }
        public override void Aktivitas()
        {
            Console.WriteLine($"{nama} memberikan tugas mata pelajaran {mataPelajaran}.");
        }
    }
}
