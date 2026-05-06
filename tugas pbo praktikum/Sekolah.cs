using System;
using System.Collections.Generic;
using System.Text;

namespace tugas_pbo_praktikum
{
    public class Sekolah
    {
        private List<Orang> listorang = new List<Orang>();
        public void TambahOrang(Orang orang)
        {
            listorang.Add(orang);
        }
        public void DaftarOrang()
        {
            foreach (var orang in listorang)
            {
                Console.WriteLine($"Nama: {orang.nama}, Umur: {orang.umur}");
                Console.WriteLine();
            }
        }
    }
}
