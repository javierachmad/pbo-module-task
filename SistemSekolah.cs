using System;
using System.Collections.Generic;

public class Orang
{
    public string Nama { get; set; }
    public int Umur { get; set; }

    public Orang(string nama, int umur)
    {
        this.Nama = nama;
        this.Umur = umur;
    }

    public void Perkenalkan()
    {
        Console.WriteLine($"Halo, nama saya {Nama} dan saya berumur {Umur} tahun.");
    }

    
    public virtual void Aktivitas()
    {
        Console.WriteLine($"{Nama} sedang melakukan aktivitas umum.");
    }

    
    public void InfoOrang()
    {
        Console.WriteLine($"Nama: {Nama}, Umur: {Umur} tahun");
    }
}

class Siswa : Orang
{
    public string Kelas { get; set; }

    public Siswa(string nama, int umur, string kelas) : base(nama, umur)
    {
        this.Kelas = kelas;
    }

    public void TampilkanInfo()
    {
        Perkenalkan();
        Console.WriteLine($"Saya adalah siswa kelas {Kelas}.");
    }


    public void Belajar()
    {
        Console.WriteLine($"{Nama} sedang belajar di kelas {Kelas}.");
    }

    // ✅ DITAMBAHKAN: override Aktivitas()
    public override void Aktivitas()
    {
        Console.WriteLine($"{Nama} aktivitasnya adalah belajar di kelas {Kelas}.");
    }
}

class Guru : Orang
{
    public string MataPelajaran { get; set; }

    public Guru(string nama, int umur, string mataPelajaran) : base(nama, umur)
    {
        this.MataPelajaran = mataPelajaran;
    }

    public void TampilkanInfo()
    {
        Perkenalkan();
        Console.WriteLine($"Saya adalah guru mata pelajaran {MataPelajaran}.");
    }

    
    public void Mengajar()
    {
        Console.WriteLine($"{Nama} sedang mengajar {MataPelajaran}.");
    }

   
    public override void Aktivitas()
    {
        Console.WriteLine($"{Nama} aktivitasnya adalah mengajar {MataPelajaran}.");
    }
}

class SiswaSD : Siswa
{
    public SiswaSD(string nama, int umur, string kelas) : base(nama, umur, kelas)
    {
    }


    public void Main()
    {
        Console.WriteLine($"{Nama} sedang bermain di lapangan SD.");
    }

    
    public override void Aktivitas()
    {
        Console.WriteLine($"{Nama} (Siswa SD) aktivitasnya adalah belajar dan bermain.");
    }
}

class SiswaSMA : Siswa
{
    public SiswaSMA(string nama, int umur, string kelas) : base(nama, umur, kelas)
    {
    }

   
    public void UjianNasional()
    {
        Console.WriteLine($"{Nama} sedang mempersiapkan Ujian Nasional.");
    }

   
    public override void Aktivitas()
    {
        Console.WriteLine($"{Nama} (Siswa SMA) aktivitasnya adalah belajar untuk Ujian Nasional.");
    }
}

class GuruMatematika : Guru
{
    public GuruMatematika(string nama, int umur, string mataPelajaran) : base(nama, umur, mataPelajaran)
    {
    }

    
    public void MengajarHitung()
    {
        Console.WriteLine($"{Nama} sedang mengajar berhitung dan rumus matematika.");
    }


    public override void Aktivitas()
    {
        Console.WriteLine($"{Nama} (Guru Matematika) aktivitasnya adalah mengajar hitung-hitungan.");
    }
}

class GuruBahasa : Guru
{
    public GuruBahasa(string nama, int umur, string mataPelajaran) : base(nama, umur, mataPelajaran)
    {
    }


    public void MengajarBahasa()
    {
        Console.WriteLine($"{Nama} sedang mengajar tata bahasa dan membaca.");
    }

    
    public override void Aktivitas()
    {
        Console.WriteLine($"{Nama} (Guru Bahasa) aktivitasnya adalah mengajar bahasa.");
    }
}



class Sekolah
{
    private List<Orang> daftarOrang = new List<Orang>();

    public void TambahOrang(Orang orang)
    {
        daftarOrang.Add(orang);
        Console.WriteLine($"{orang.Nama} berhasil ditambahkan ke sekolah.");
    }

    public void DaftarOrang()
    {
        Console.WriteLine("\n===== DAFTAR SEMUA ORANG DI SEKOLAH =====");
        foreach (Orang o in daftarOrang)
        {
            o.InfoOrang();
        }
        Console.WriteLine("==========================================\n");
    }
}