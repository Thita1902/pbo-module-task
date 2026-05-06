using System;
using System.Collections.Generic;
using System.Text;

namespace tugas_pbo_praktikum
{
    public class Orang
    {
        public string nama;
        public int umur;

        public Orang(string nama, int umur)
        {
            this.nama = nama;
            this.umur = umur;
        }

        public virtual void Aktivitas()
        {
            Console.WriteLine($"{nama} sedang beraktivitas.");
        }

        public virtual void InfoOrang()
        {
            Console.WriteLine($"Nama : {nama}");
            Console.WriteLine($"Umur : {umur} tahun");
        }
    }
}
