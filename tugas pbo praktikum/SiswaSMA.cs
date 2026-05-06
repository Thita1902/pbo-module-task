using System;
using System.Collections.Generic;
using System.Text;

namespace tugas_pbo_praktikum
{
    public class SiswaSMA : Siswa
    {
        public SiswaSMA(string nama, int umur, string kelas) : base(nama, umur, kelas)
        {
        }
        public void UjianNasional()
        {
            Console.WriteLine($"{nama} kemarin mengikuti ujian nasional di kelas {kelas}.");
        }
        public override void Aktivitas()
        {
            Console.WriteLine($"{nama} kemarin sedang mengikuti ujian nasional di kelas {kelas}.");
        }
    }
}
