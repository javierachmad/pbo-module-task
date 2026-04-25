class Program
{
    static void Main(string[] args)
    {
        // a. Buat objek sekolah
        Sekolah sekolah = new Sekolah();

        // b. Buat beberapa objek orang
        SiswaSD siswaSD = new SiswaSD("Budi", 10, "4 SD");
        SiswaSMA siswaSMA = new SiswaSMA("Ani", 17, "12 IPA");
        GuruMatematika guruMat = new GuruMatematika("Pak Eko", 40, "Matematika");
        GuruBahasa guruBhs = new GuruBahasa("Bu Sari", 35, "Bahasa Indonesia");

        // c. Tambahkan ke sekolah
        Console.WriteLine("===== MENAMBAHKAN KE SEKOLAH =====");
        sekolah.TambahOrang(siswaSD);
        sekolah.TambahOrang(siswaSMA);
        sekolah.TambahOrang(guruMat);
        sekolah.TambahOrang(guruBhs);

        // d. Tampilkan semua data
        sekolah.DaftarOrang();

        // e. Demonstrasikan polymorphism
        Console.WriteLine("===== DEMONSTRASI POLYMORPHISM =====");
        List<Orang> semuaOrang = new List<Orang> { siswaSD, siswaSMA, guruMat, guruBhs };
        foreach (Orang o in semuaOrang)
        {
            o.Aktivitas(); // Memanggil versi override masing-masing
        }

        // f. Panggil method khusus
        Console.WriteLine("\n===== METHOD KHUSUS =====");
        siswaSD.Main();
        siswaSMA.UjianNasional();
        guruMat.MengajarHitung();
        guruBhs.MengajarBahasa();
    }
}