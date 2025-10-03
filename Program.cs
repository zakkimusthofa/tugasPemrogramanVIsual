using System;

class Program
{
    static void Main()
    {
        // Input Data Diri
        Console.Write("Masukkan Nama: ");
        string nama = Console.ReadLine();

        Console.Write("Masukkan Program Studi: ");
        string prodi = Console.ReadLine();

        Console.Write("Masukkan Nama Kampus: ");
        string kampus = Console.ReadLine();

        Console.Write("Masukkan Hobi: ");
        string hobi = Console.ReadLine();

        // Output Data Diri
        Console.WriteLine();
        Console.WriteLine($"Halo, nama saya adalah {nama}");
        Console.WriteLine($"Saya kuliah pada jurusan {prodi} di {kampus}");
        Console.WriteLine($"Saya memiliki hobi {hobi}");
        Console.WriteLine();

        // Input Dua Bilangan pertama yang akan di operasikan
        Console.Write("Masukkan bilangan pertama: ");
        int bilPertama = Convert.ToInt32(Console.ReadLine());

        // Input Dua Bilangan kedua yang akan di operasikan
        Console.Write("Masukkan bilangan kedua: ");
        int bilKedua = Convert.ToInt32(Console.ReadLine());

        // Math Abs untuk memastikan nilai tidak pernah minus
        int tambah = bilPertama + bilKedua;
        int kurang = Math.Abs(bilPertama - bilKedua);
        int kali = bilPertama * bilKedua;
        double bagi = (bilKedua != 0) ? Math.Abs((double)bilPertama / bilKedua) : 0; // Hindari pembagian nol
        
        int mod = (bilKedua != 0) ? Math.Abs(bilPertama % bilKedua) : 0;

        // Output Hasil Operasi
        Console.WriteLine();
        Console.WriteLine($"Hasil penjumlahan: {tambah}");
        Console.WriteLine($"Hasil pengurangan : {kurang}");
        Console.WriteLine($"Hasil perkalian: {kali}");
        Console.WriteLine($"Hasil pembagian: {bagi}");
        Console.WriteLine($"Hasil modulus: {mod}");
    }
}
