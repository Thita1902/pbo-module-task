using System;
using System.Collections.Generic;
using System.Text;

namespace tugas_pbo_praktikum
{
    public class GuruBahasa : Guru
    {
        public GuruBahasa(string nama, int umur, string mataPelajaran) : base(nama, umur, mataPelajaran)
        {
        }

        public void MengajarBahasa()
        {
            Console.WriteLine($"{nama} sedang mengajar mata pelajaran {mataPelajaran}.");
        }
        public override void Aktivitas()
        {
            Console.WriteLine($"{nama} sedang memberikan tugas pada mata pelajaran {mataPelajaran}.");
        }

    }
}
