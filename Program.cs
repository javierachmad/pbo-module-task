class Program
{
    static void Main(string[] args)
    {
        
        Sekolah sekolah = new Sekolah();

        
        SiswaSD siswaSD = new SiswaSD("Budi", 10, "4 SD");
        SiswaSMA siswaSMA = new SiswaSMA("Ani", 17, "12 IPA");
        GuruMatematika guruMat = new GuruMatematika("Pak Eko", 40, "Matematika");
        GuruBahasa guruBhs = new GuruBahasa("Bu Sari", 35, "Bahasa Indonesia");

        
        Console.WriteLine("===== MENAMBAHKAN KE SEKOLAH =====");
        sekolah.TambahOrang(siswaSD);
        sekolah.TambahOrang(siswaSMA);
        sekolah.TambahOrang(guruMat);
        sekolah.TambahOrang(guruBhs);


        sekolah.DaftarOrang();

        
        Console.WriteLine("===== DEMONSTRASI POLYMORPHISM =====");
        List<Orang> semuaOrang = new List<Orang> { siswaSD, siswaSMA, guruMat, guruBhs };
        foreach (Orang o in semuaOrang)
        {
            o.Aktivitas(); 
        }

        
        Console.WriteLine("\n===== METHOD KHUSUS =====");
        siswaSD.Main();
        siswaSMA.UjianNasional();
        guruMat.MengajarHitung();
        guruBhs.MengajarBahasa();
    }
}