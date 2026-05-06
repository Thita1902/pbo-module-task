using tugas_pbo_praktikum;

class Program
{
    static void Main(string[] args)
    {
        Sekolah sekolah = new Sekolah();

        GuruMatematika gurumtk = new GuruMatematika("Rizkadi", 29, "Matematika");
        GuruBahasa gurubhs = new GuruBahasa("Teo", 28, "Bahasa Korea");
        SiswaSMA siswasma = new SiswaSMA("Mita", 17, "XI IPA 1");
        SiswaSD siswasd = new SiswaSD("Leo", 12, "IV SD");

        sekolah.TambahOrang(gurumtk);
        sekolah.TambahOrang(gurubhs);
        sekolah.TambahOrang(siswasma);
        sekolah.TambahOrang(siswasd);

        sekolah.DaftarOrang();

        List<Orang> list = new List<Orang>()
        {
            gurumtk,
            gurubhs,
            siswasd,
            siswasma
        };

        foreach (Orang o in list)
        {
            o.Aktivitas();
        }

        gurumtk.MengajarHitung();
        gurubhs.MengajarBahasa();
        siswasma.UjianNasional();
        siswasd.Main();

        //soal nomer 1
        gurubhs.Aktivitas();
        siswasd.Aktivitas();

        //soal nomer 2
        gurumtk.MengajarHitung();

        //soal nomer 3
        gurumtk.InfoOrang();

        //soal nomer 4
        siswasma.UjianNasional();

        //soal nomer 5
        Orang siswasd2 = new SiswaSD("Mawar", 10, "V SD");
        sekolah.TambahOrang(siswasd2);
        siswasd2.Aktivitas();
    }
}