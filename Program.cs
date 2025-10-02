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

        // Input Dua Bilangan
        Console.Write("Masukkan bilangan pertama: ");
        int a = Convert.ToInt32(Console.ReadLine());

        Console.Write("Masukkan bilangan kedua: ");
        int b = Convert.ToInt32(Console.ReadLine());

        // Pastikan hasil tidak minus → ambil nilai absolut
        int tambah = a + b;
        int kurang = Math.Abs(a - b);
        int kali = a * b;
        double bagi = (b != 0) ? Math.Abs((double)a / b) : 0; // Hindari pembagian nol
        int mod = (b != 0) ? Math.Abs(a % b) : 0;

        // Output Hasil Operasi
        Console.WriteLine();
        Console.WriteLine($"Hasil penjumlahan: {tambah}");
        Console.WriteLine($"Hasil pengurangan (tidak minus): {kurang}");
        Console.WriteLine($"Hasil perkalian: {kali}");
        Console.WriteLine($"Hasil pembagian: {bagi}");
        Console.WriteLine($"Hasil modulus: {mod}");
    }
}
